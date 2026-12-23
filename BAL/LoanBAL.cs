using DAL;
using Model;

namespace BAL
{
    public class LoanBAL
    {
        private readonly LoanDAL loanDAL;
        public LoanBAL(string connectionstring, int _id)
        {
            loanDAL = new LoanDAL(connectionstring, _id);
        }
        public LoanPaymentModel GetLoanDetailsById(int id)
        {
            LoanPaymentModel model = loanDAL.GetLoanDetailsById(id) ?? new LoanPaymentModel();
            LoanRequestedDetailsModel? loan = model.MasterId > 0
                ? loanDAL.getLoanRequiredDetails(model.MasterId)
                : null;

            if (loan != null)
            {
                model.ActualFees = loan.ActualFees;
                model.LoanApproved = loan.LoanApproved;
            }

            if (model != null)
            {
                model.currentDue = new CurrentDueModel();

                if (model.loanPayments != null && model.loanPayments.Count > 0)
                {

                    var lastEMIPaymemt = model.loanPayments.Where(x => !x.IsPrepayment && x.PaymentStatus == "SUCCESS").OrderBy(x => x.CreatedDate).LastOrDefault();
                    var lastpaymemtforbalance = model.loanPayments.OrderBy(x => x.CreatedDate).LastOrDefault();
                    var historypayment = model.loanPayments.Where(x => !string.IsNullOrEmpty(x.PaymentStatus)).OrderByDescending(x => x.CreatedDate);
                    var lastpaymemtdate = lastEMIPaymemt?.PaymentMadeDate ?? null;
                    DateTime? lastpaymemtdateandday = null;
                    if (lastpaymemtdate != null)
                    {
                        int year = lastpaymemtdate?.Year ?? 0;
                        int Month = lastpaymemtdate?.Month ?? 0;
                        lastpaymemtdateandday = new DateTime(year, Month, 3);
                    }

                    generateUpcomingPayments(model, model.Balance, true, lastpaymemtdateandday);


                    DateTime thisMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 3);
                    var expireddates = model.loanPayments?.Where(x => x.UpcomingPaymentDate < thisMonth && x.IsUpcoming == true && (
                                        (lastpaymemtdateandday != null && x.UpcomingPaymentDate > lastpaymemtdateandday) || (lastpaymemtdateandday == null && 1 == 1)));

                    decimal previousdue = 0, penalty = 0, PreviousEmiDues = 0;
                    if (expireddates != null && expireddates.Any())
                    {
                        foreach (var item in expireddates)
                        {
                            previousdue += item.TotalPayment + penalty;
                            PreviousEmiDues += item.TotalPayment;
                            if (item.PaymentMadeDate.Month != DateTime.Now.Month)
                            {
                                penalty += Math.Round(model.PenaltyAmount == 0 ? previousdue * Convert.ToDecimal(0.01) * Convert.ToDecimal(model.PenaltyPercentage) : model.PenaltyAmount);

                            }
                            else
                            {
                                var days = (item.UpcomingPaymentDate.AddMonths(1).AddDays(-3) - item.UpcomingPaymentDate).TotalDays;

                                decimal monthinterest = (model.PenaltyAmount == 0 ? previousdue * Convert.ToDecimal(0.01) * Convert.ToDecimal(model.PenaltyPercentage) : model.PenaltyAmount);
                                decimal dailyinterest = monthinterest == 0 ? 0 : Convert.ToDecimal(monthinterest) / Convert.ToDecimal(DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                                penalty += Convert.ToDecimal(dailyinterest) * Convert.ToDecimal(days);
                            }
                        }
                    }
                    model.currentDue.Penalty = Math.Round(penalty);
                    model.currentDue.PreviousDue = previousdue;
                    model.currentDue.PreviousEmiDues = PreviousEmiDues;
                    generatePenaltyAmount(model, historypayment);

                }
                else
                {
                    generateUpcomingPayments(model);
                    generatepenalty1(model);
                }
            }
            return model;
        }

        public int SaveBulkPayment(MakingPaymentModel model)
        {
            return loanDAL.SaveBulkPayment(model);
        }
        public int UpdatePaymentStatus(int historyId, string status)
        {
            return loanDAL.UpdatePaymentStatus(historyId, status);
        }
        public int SaveEMIPayment(MakingPaymentModel model)
        {
            return loanDAL.SaveEMIPayment(model);
        }
        public int SavePaymentApplication(LoanapplicationpaymentmasterModel model)
        {
            return loanDAL.SavePaymentApplication(model);
        }
        public LoanapplicationpaymentmasterModel GetLoanApplicationById(int loanId, int masterId)
        {
            return loanDAL.GetLoanApplicationById(loanId, masterId);
        }
        public LoanCalculationConfigurationModel getSubsidyDetails(decimal LoanSanctionedAmount, int schemeid, int communityid)
        {
            var details = loanDAL.getSubsidyDetails(schemeid);
            var filtereddetails = details.Where(x => x.CommunityId == communityid && x.ValidFrom < DateTime.Now && x.ValidTo > DateTime.Now).FirstOrDefault();
            if (filtereddetails == null)
            {
                return null;
            }
            var range = filtereddetails.RangeList?.Where(x => x.LoanAmountRangeFrom < LoanSanctionedAmount && x.LoanAmountRangeTo > LoanSanctionedAmount).ToList();
            if (range == null || range.Count <= 0)
            {
                return null;
            }
            else
            {
                filtereddetails.RangeList = range;
            }
            return filtereddetails;
        }

        private static void generatepenalty1(LoanPaymentModel model)
        {
            DateTime thisMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 3);

            var expireddates = model.loanPayments?.Where(x => x.UpcomingPaymentDate < thisMonth);
            var upcomingdates = model.loanPayments?.Where(x => x.UpcomingPaymentDate >= thisMonth);
            var futuredates = model.loanPayments?.Where(x => x.UpcomingPaymentDate > thisMonth);

            var currentdate = upcomingdates?.FirstOrDefault();
            model.loanPayments = futuredates?.Where(x => x.UpcomingPaymentDate != currentdate?.UpcomingPaymentDate)?.ToList();

            decimal previousdue = 0, penalty = 0, PreviousEmiDues = 0;

            if (model.currentDue == null)
            {
                model.currentDue = new CurrentDueModel();
            }
            if (expireddates != null && expireddates.Any())
            {
                int index = 0;
                foreach (var item in expireddates)
                {
                    previousdue += item.TotalPayment + penalty; ;
                    PreviousEmiDues += item.TotalPayment;
                    penalty += Math.Round(model.PenaltyAmount == 0 ? (previousdue + penalty) * Convert.ToDecimal(0.01) * Convert.ToDecimal(model.PenaltyPercentage) : model.PenaltyAmount);
                    //penalty += Math.Round((previousdue + penalty) * Convert.ToDecimal(0.1 / 12));
                    index++;
                }

                model.currentDue.Penalty = penalty;
                model.currentDue.PreviousDue = previousdue;
                model.currentDue.PreviousEmiDues = PreviousEmiDues;
            }

            if (currentdate != null)
            {
                decimal interestamount = 0;
                if (currentdate.UpcomingPaymentDate < DateTime.Now)
                {
                    var days = (DateTime.Now - currentdate.UpcomingPaymentDate).TotalDays;
                    decimal monthinterest = model.PenaltyAmount == 0 ? (currentdate.TotalPayment + previousdue) * Convert.ToDecimal(0.01) * Convert.ToDecimal(model.PenaltyPercentage) : model.PenaltyAmount;
                    //decimal monthinterest = ((currentdate.TotalPayment + previousdue) * Convert.ToDecimal(0.1 / 12));
                    decimal dailyinterest = monthinterest == 0 ? 0 : Convert.ToDecimal(monthinterest) / Convert.ToDecimal(DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    interestamount = Convert.ToDecimal(dailyinterest) * Convert.ToDecimal(days);
                }
                model.currentDue.EMIDueDate = currentdate.UpcomingPaymentDate;
                model.currentDue.LoanEMI = currentdate.TotalPayment;
                model.currentDue.TotalDue = currentdate.TotalPayment + previousdue + penalty + Math.Round(interestamount);
                model.currentDue.Penalty += Math.Round(interestamount);
                model.currentDue.PreviousDue = previousdue;
                model.currentDue.PreviousEmiDues = PreviousEmiDues;
            }
            else
            {
                var currentmonthdate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 3);
                var lastdate = expireddates?.OrderBy(x => x.UpcomingPaymentDate).LastOrDefault();
                if (lastdate != null)
                {
                    decimal interestamount = 0;
                    while (lastdate.UpcomingPaymentDate < currentmonthdate)
                    {
                        penalty += Math.Round(model.PenaltyAmount == 0 ? previousdue * Convert.ToDecimal(0.01) * Convert.ToDecimal(model.PenaltyPercentage) : model.PenaltyAmount);
                        model.currentDue.LoanEMI = 0;
                        model.currentDue.TotalDue = previousdue + penalty + Math.Round(interestamount);
                        model.currentDue.PreviousDue = previousdue;

                        lastdate.UpcomingPaymentDate = lastdate.UpcomingPaymentDate.AddMonths(1);
                    }
                    model.currentDue.Penalty += Math.Round(interestamount) + penalty;
                    model.currentDue.EMIDueDate = currentmonthdate;
                    model.currentDue.PreviousEmiDues = PreviousEmiDues;
                }
                else
                {
                    model.currentDue = null;
                }
            }
        }
        private static void generatePenaltyAmount(LoanPaymentModel model, IEnumerable<LoanPaymentScheduleModel> historypayment)
        {
            if (model.currentDue == null)
            {
                model.currentDue = new CurrentDueModel();
            }
            DateTime thisMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 3);

            var expireddates = model.loanPayments?.Where(x => x.UpcomingPaymentDate < thisMonth);
            var upcomingdates = model.loanPayments?.Where(x => x.UpcomingPaymentDate >= thisMonth);
            var futuredates = model.loanPayments?.Where(x => x.UpcomingPaymentDate > thisMonth);

            var currentdate = upcomingdates?.FirstOrDefault();
            model.loanPayments = futuredates?.Where(x => x.UpcomingPaymentDate != currentdate?.UpcomingPaymentDate).ToList();
            model.loanPayments?.AddRange(historypayment.ToList());

            decimal previousdue = model.currentDue.PreviousDue, penalty = model.currentDue.Penalty, PreviousEmiDues = model.currentDue.PreviousEmiDues;

            if (currentdate != null)
            {
                decimal interestamount = 0;
                if (currentdate.UpcomingPaymentDate < DateTime.Now)
                {

                    var days = (DateTime.Now - currentdate.UpcomingPaymentDate).TotalDays;
                    decimal monthinterest = model.PenaltyAmount == 0 ? (currentdate.TotalPayment + previousdue) * Convert.ToDecimal(0.01) * Convert.ToDecimal(model.PenaltyPercentage) : model.PenaltyAmount;
                    decimal dailyinterest = monthinterest == 0 ? 0 : Convert.ToDecimal(monthinterest) / Convert.ToDecimal(DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    interestamount = Convert.ToDecimal(dailyinterest) * Convert.ToDecimal(days);
                }
                model.currentDue.EMIDueDate = currentdate.UpcomingPaymentDate;
                model.currentDue.LoanEMI = currentdate.TotalPayment;
                model.currentDue.TotalDue = Math.Round(currentdate.TotalPayment + previousdue + penalty + Math.Round(interestamount), 2);
                model.currentDue.Penalty += Math.Round(interestamount);
                model.currentDue.PreviousDue = Math.Round(previousdue, 2);
                model.currentDue.PreviousEmiDues = PreviousEmiDues;
            }
        }
        private static void generateUpcomingPayments(LoanPaymentModel model, decimal balanceAmount = 0, bool useBalance = false, DateTime? startdate = null)
        {
            if (model == null || model.LoanTenure <= 0)
            {
                return;
            }
            decimal balance = useBalance ? balanceAmount : model.Principle;
            decimal priciple = Math.Round(model.LoanAmount / model.LoanTenure, 2);
            decimal interest = Math.Round(model.TotalInterestAmount / model.LoanTenure, 2);
            getLoanPaymentsList(model, balance, priciple, interest, useBalance ? (startdate == null ? model.LoanPaymentstarted : startdate ?? DateTime.Now) : model.LoanPaymentstarted);
        }
        private static void getLoanPaymentsList(LoanPaymentModel model, decimal balance, decimal priciple, decimal interest, DateTime startdate)
        {
            if (model.loanPayments == null)
                model.loanPayments = new List<LoanPaymentScheduleModel>();

            List<DateTime> dates = new List<DateTime>();
            DateTime usedAfterOvereddate = new DateTime();
            DateTime startedDate = new DateTime(startdate.Year, startdate.Month, 3);
            DateTime LoanPaymentstarted = new DateTime(model.LoanPaymentstarted.Year, model.LoanPaymentstarted.Month, 3);
            DateTime Upcomingemiduedate = new DateTime(startdate.Year, startdate.Month, 3);
            int monthly = 0, quarterly = 0, halfyearly = 0, yearly = 0;
            decimal Principles = 0, Interests = 0, TotalPayments = 0, Totalbalance = 0, previousdue = 0, previousbalance = 0;

            if (model.LoanTenure < 3 && model.LoanScheduletype == "QUARTERLY" && balance > 0)
            {
                Upcomingemiduedate = Upcomingemiduedate.AddMonths(3);
                LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                loan.Principle = model.LoanAmount;
                loan.Interest = model.TotalInterestAmount;
                loan.TotalPayment = model.LoanAmount + model.TotalInterestAmount;
                loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                loan.UpcomingPaymentDate = Upcomingemiduedate;
                loan.Balance = 0;
                model.loanPayments.Add(loan);

            }
            else if (model.LoanTenure < 6 && model.LoanScheduletype == "HALF-YEARLY" && balance > 0)
            {
                Upcomingemiduedate = Upcomingemiduedate.AddMonths(6);
                LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                loan.Principle = model.LoanAmount;
                loan.Interest = model.TotalInterestAmount;
                loan.TotalPayment = model.LoanAmount + model.TotalInterestAmount;
                loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                loan.UpcomingPaymentDate = Upcomingemiduedate;
                loan.Balance = 0;
                model.loanPayments.Add(loan);

            }
            else if (model.LoanTenure < 12 && model.LoanScheduletype == "YEARLY" && balance > 0)
            {
                Upcomingemiduedate = Upcomingemiduedate.AddMonths(12);
                LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();
                loan.Principle = model.LoanAmount;
                loan.Interest = model.TotalInterestAmount;
                loan.TotalPayment = model.LoanAmount + model.TotalInterestAmount;
                loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                loan.UpcomingPaymentDate = Upcomingemiduedate;
                loan.Balance = 0;
                model.loanPayments.Add(loan);

            }
            else
            {
                for (int i = 0; i <= model.LoanTenure; i++)
                {
                    DateTime currentMonth = LoanPaymentstarted;

                    if (model.LoanScheduletype == "MONTHLY")
                    {
                        if (currentMonth >= startedDate)
                        {
                            dates.Add(currentMonth);
                        }
                    }
                    else if (model.LoanScheduletype == "QUARTERLY")
                    {
                        if (quarterly == 3)
                        {
                            if (currentMonth >= startedDate)
                            {
                                dates.Add(currentMonth);
                            }
                            quarterly = 0;
                        }
                    }
                    else if (model.LoanScheduletype == "HALF-YEARLY")
                    {
                        if (halfyearly == 6)
                        {
                            if (currentMonth >= startedDate)
                            {
                                dates.Add(currentMonth);
                            }
                            halfyearly = 0;
                        }
                    }
                    else if (model.LoanScheduletype == "YEARLY")
                    {
                        if (yearly == 12)
                        {
                            if (currentMonth >= startedDate)
                            {
                                dates.Add(currentMonth);
                            }
                            yearly = 0;
                        }
                    }
                    LoanPaymentstarted = LoanPaymentstarted.AddMonths(1);
                    monthly++;
                    quarterly++;
                    halfyearly++;
                    yearly++;
                }
                int runningmonths = 0;
                while (balance > 0)
                {
                    Upcomingemiduedate = Upcomingemiduedate.AddMonths(1);
                    LoanPaymentScheduleModel loan = new LoanPaymentScheduleModel();

                    Principles = Principles + priciple;
                    Interests = Interests + interest;
                    TotalPayments = Interests + Principles;

                    balance = balance - (priciple + interest);
                    if (balance <= 0)
                    {
                        Principles = Interests = Totalbalance = 0;
                        TotalPayments = previousbalance == 0 ? TotalPayments + balance : previousbalance;
                        balance = 0;
                    }
                    loan.IsUpcoming = true;

                    if (dates != null && dates.Count() > 0 && dates.Contains(Upcomingemiduedate))
                    {
                        loan.Principle = Principles;
                        loan.Interest = Interests;
                        loan.TotalPayment = TotalPayments;
                        loan.Balance = balance;

                        loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                        loan.UpcomingPaymentDate = Upcomingemiduedate;
                        model.loanPayments.Add(loan);

                        previousdue = TotalPayments;
                        previousbalance = balance;
                        Principles = Interests = TotalPayments = 0;

                        usedAfterOvereddate = Upcomingemiduedate;
                        dates.Remove(Upcomingemiduedate);
                    }
                    else if (Principles == 0 && Interests == 0 && Totalbalance == 0)
                    {

                        loan.Principle = Principles;
                        loan.Interest = Interests;
                        loan.TotalPayment = TotalPayments;
                        loan.Balance = balance;


                        if (model.LoanScheduletype == "MONTHLY")
                        {
                            usedAfterOvereddate = usedAfterOvereddate.AddMonths(1);
                        }
                        else if (model.LoanScheduletype == "QUARTERLY")
                        {
                            usedAfterOvereddate = usedAfterOvereddate.AddMonths(3);
                        }
                        else if (model.LoanScheduletype == "HALF-YEARLY")
                        {
                            usedAfterOvereddate = usedAfterOvereddate.AddMonths(6);
                        }
                        else if (model.LoanScheduletype == "YEARLY")
                        {
                            usedAfterOvereddate = usedAfterOvereddate.AddMonths(12);
                        }

                        loan.year = usedAfterOvereddate.ToString("MMM-yyyy");
                        loan.UpcomingPaymentDate = usedAfterOvereddate;

                        model.loanPayments.Add(loan);
                    }
                    else
                    {
                        runningmonths++;

                        loan.Principle = Principles;
                        loan.Interest = Interests;
                        loan.TotalPayment = TotalPayments;
                        loan.Balance = balance;


                        if (model.LoanScheduletype == "MONTHLY" && runningmonths == 1)
                        {
                            runningmonths = 0;
                            loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                            loan.UpcomingPaymentDate = Upcomingemiduedate;

                            model.loanPayments.Add(loan);
                            previousdue = TotalPayments;
                            previousbalance = balance;
                            usedAfterOvereddate = Upcomingemiduedate;
                            Principles = Interests = TotalPayments = 0;
                        }
                        else if (model.LoanScheduletype == "QUARTERLY" && runningmonths == 3)
                        {
                            runningmonths = 0;
                            loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                            loan.UpcomingPaymentDate = Upcomingemiduedate;

                            model.loanPayments.Add(loan);
                            previousdue = TotalPayments;
                            previousbalance = balance;
                            usedAfterOvereddate = Upcomingemiduedate;
                            Principles = Interests = TotalPayments = 0;
                        }
                        else if (model.LoanScheduletype == "HALF-YEARLY" && runningmonths == 6)
                        {
                            runningmonths = 0;
                            loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                            loan.UpcomingPaymentDate = Upcomingemiduedate;

                            model.loanPayments.Add(loan);
                            previousdue = TotalPayments;
                            previousbalance = balance;
                            usedAfterOvereddate = Upcomingemiduedate;
                            Principles = Interests = TotalPayments = 0;
                        }
                        else if (model.LoanScheduletype == "YEARLY" && runningmonths == 12)
                        {
                            runningmonths = 0;
                            loan.year = Upcomingemiduedate.ToString("MMM-yyyy");
                            loan.UpcomingPaymentDate = Upcomingemiduedate;

                            model.loanPayments.Add(loan);
                            previousdue = TotalPayments;
                            previousbalance = balance;
                            usedAfterOvereddate = Upcomingemiduedate;
                            Principles = Interests = TotalPayments = 0;
                        }

                    }
                }
            }
        }
    }
}
