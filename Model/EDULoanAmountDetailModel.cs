namespace Model
{
    public class EDULoanAmountDetailModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }

        public string? Particulars { get; set; } = string.Empty;

        public decimal? Actual_TuitionFees { get; set; }
        public decimal? Actual_ExaminationFees { get; set; }
        public decimal? Actual_BookOrStationaryOrEquipmentFees { get; set; }
        public decimal? Actual_HostelFees { get; set; }
        public decimal? Actual_MessFees { get; set; }
        public decimal? Actual_OtherFees { get; set; }
        public decimal? Actual_TotalFees { get; set; }


        public decimal? Required_TuitionFees { get; set; }
        public decimal? Required_ExaminationFees { get; set; }
        public decimal? Required_BookOrStationaryOrEquipmentFees { get; set; }
        public decimal? Required_HostelFees { get; set; }
        public decimal? Required_MessFees { get; set; }
        public decimal? Required_OtherFees { get; set; }
        public decimal? Required_TotalFees { get; set; }

        public bool IsValid { get; set; }
    }
}
