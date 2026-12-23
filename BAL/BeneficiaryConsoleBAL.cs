using DAL;
using Model.BeneficiaryConsole;
using MySql.Data.MySqlClient;
using System.Collections.Concurrent;
using System.Data;
using System.Text;
using Utils;

namespace BAL
{
    public interface IConsoleCache
    {
        bool TryGetValue<T>(string key, out T? value);
        void Set<T>(string key, T value, TimeSpan ttl);
    }

    public sealed class BeneficiaryConsoleBAL
    {
        private readonly BeneficiaryConsoleDAL _dal;
        private readonly BeneficiaryConsoleOptions _options;
        private readonly IConsoleCache _cache;

        // Tracks in-flight async jobs (Catalogue counts & Summary reports) for 15s wait + 4s polling (NFR-05)
        private static readonly ConcurrentDictionary<string, AsyncJobEntry> ActiveJobs = new();

        private sealed class AsyncJobEntry
        {
            public Task<object>? Task { get; set; }
            public string ProgressText { get; set; } = "Counting records\u2026";
            public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
            public string? Error { get; set; }
        }

        private static readonly List<SummaryReportDefinitionDto> SummaryCatalogue = new()
        {
            new() { Key = "district_counts", Group = "Approvals", Title = "District wise application counts", Footnote = "Submitted and saved applications grouped by district." },
            new() { Key = "monthly_approvals", Group = "Approvals", Title = "Approval counts by month", Footnote = "Monthly applications with approved, pending, rejected and approval rate." },
            new() { Key = "eligible_by_scheme", Group = "Approvals", Title = "Eligible beneficiaries by scheme", Footnote = "Distinct applicants matching active scheme configuration rules." },
            new() { Key = "status_bucket_counts", Group = "Approvals", Title = "Application stage bucket counts", Footnote = "Applications grouped by stage bucket." },
            new() { Key = "approval_status_counts", Group = "Approvals", Title = "Detailed approval status counts", Footnote = "Counts by status code including saved drafts." },

            new() { Key = "duplicate_aadhaar", Group = "Data quality", Title = "Duplicate Aadhaar numbers", Footnote = "Normalised 12-digit Aadhaar numbers shared by more than one application." },
            new() { Key = "duplicate_mobile", Group = "Data quality", Title = "Duplicate mobile numbers", Footnote = "Normalised 10-digit mobile numbers shared by more than one application." },
            new() { Key = "missing_aadhaar", Group = "Data quality", Title = "Applications with no Aadhaar recorded", Footnote = "Applications missing a valid 12-digit Aadhaar number." },

            new() { Key = "registrations_by_day", Group = "Registrations", Title = "Applications by day", Footnote = "Daily intake counts by status and Aadhaar presence." },
            new() { Key = "registrations_by_month", Group = "Registrations", Title = "Applications by month", Footnote = "Monthly intake counts by status and Aadhaar presence." },
            new() { Key = "registered_detailed", Group = "Registrations", Title = "Registered applications (detailed)", Footnote = "Newest first, capped at 5,000 rows in browser/Excel summary; use Detailed Report for full export." },

            new() { Key = "by_district", Group = "Breakdown", Title = "Beneficiaries by district", Footnote = "Share of filtered applications across districts." },
            new() { Key = "by_gender", Group = "Breakdown", Title = "Beneficiaries by gender", Footnote = "Share of filtered applications across genders." },
            new() { Key = "by_age_band", Group = "Breakdown", Title = "Beneficiaries by age band", Footnote = "Age bands: Under 18, 18-25, 26-35, 36-45, 46-60, Over 60, Not readable." },
            new() { Key = "active_vs_inactive", Group = "Breakdown", Title = "Active versus inactive applications", Footnote = "Always ignores the Status/Membership filter." },
            new() { Key = "verification_summary", Group = "Breakdown", Title = "Aadhaar, ration card and TNCWWB verification", Footnote = "Counts overlap where multiple identifiers are recorded." }
        };

        public BeneficiaryConsoleBAL(string connectionString, BeneficiaryConsoleOptions options, IConsoleCache cache)
        {
            _options = options;
            _cache = cache;
            _dal = new BeneficiaryConsoleDAL(connectionString, options.CommandTimeoutSeconds);
        }

        public ConsoleOfficerScope GetOfficerScope(int userId)
        {
            string key = $"bc:scope:{userId}";
            if (_cache.TryGetValue(key, out ConsoleOfficerScope? cached) && cached != null)
                return cached;

            var scope = _dal.GetOfficerScope(userId);
            _cache.Set(key, scope, TimeSpan.FromMinutes(Math.Max(1, _options.ScopeCacheMinutes)));
            return scope;
        }

        public DirectoryFilterOptionsDto GetFilterOptions(ConsoleOfficerScope scope)
        {
            string scopeKey = scope.IsUnrestrictedDistricts
                ? "all"
                : string.Join("-", scope.DistrictIds);
            string key = $"bc:filters:{scopeKey}:{scope.IsUnrestrictedSchemes}:{string.Join("-", scope.SchemeIds)}";
            if (_cache.TryGetValue(key, out DirectoryFilterOptionsDto? cached) && cached != null)
                return cached;

            var opts = _dal.GetFilterOptions(scope);
            _cache.Set(key, opts, TimeSpan.FromMinutes(Math.Max(1, _options.LookupCacheMinutes)));
            return opts;
        }

        public LocalBodyCascadeResponse GetLocalBodyCascade(ConsoleOfficerScope scope, List<string>? districts, string? area, List<int>? blockIds)
            => _dal.GetLocalBodyCascade(scope, districts, area, blockIds);

        public DirectoryPagedResponse SearchDirectory(DirectorySearchRequest req, ConsoleOfficerScope scope)
            => _dal.SearchDirectory(req, scope, _options.Privacy);

        public MultiSearchResponse SearchMultiValues(string query, string statusFilter, ConsoleOfficerScope scope)
        {
            var parsed = SearchTokenParser.Parse(query);
            if (parsed.IsNotProvidedOnly)
            {
                var notProvided = _dal.SearchDirectory(new DirectorySearchRequest
                {
                    Query = "Not provided",
                    StatusFilter = statusFilter,
                    Page = 1,
                    PageSize = 50
                }, scope, _options.Privacy);
                return new MultiSearchResponse
                {
                    SearchedCount = 1,
                    MatchedTermCount = notProvided.TotalCount > 0 ? 1 : 0,
                    NotFoundCount = notProvided.TotalCount == 0 ? 1 : 0,
                    MemberMatches = notProvided.Items,
                    Terms = new List<MultiSearchTermDto>
                    {
                        new()
                        {
                            ValueSearched = "Not provided",
                            ReadAs = "Missing identifier",
                            MatchCount = notProvided.TotalCount,
                            ResultLabel = $"{notProvided.TotalCount} matched"
                        }
                    }
                };
            }
            return _dal.SearchMultiValues(parsed, statusFilter, scope, _options.Privacy);
        }

        public DuplicatePanelResponse GetDuplicatePanel(int masterId, ConsoleOfficerScope scope)
            => _dal.GetDuplicatePanel(masterId, scope, _options.Privacy);

        public BeneficiaryProfileResponse? GetProfile(int masterId, ConsoleOfficerScope scope)
        {
            var raw = _dal.GetProfileRaw(masterId, scope);
            if (raw == null) return null;

            var dr = raw.HeadRow;
            string first = dr["FirstName"]?.ToString()?.Trim() ?? string.Empty;
            string last = dr["LastName"]?.ToString()?.Trim() ?? string.Empty;
            string fullName = $"{first} {last}".Trim();
            if (string.IsNullOrWhiteSpace(fullName)) fullName = "\u2014";

            string initials = string.Join("", fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(w => char.ToUpperInvariant(w[0])));
            if (string.IsNullOrEmpty(initials)) initials = "B";

            var profile = new BeneficiaryProfileResponse
            {
                MasterId = masterId,
                LatestMasterId = masterId,
                ApplicantId = dr["ApplicantId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ApplicantId"]),
                MemberName = fullName,
                Initials = initials,
                District = dr["DistrictLabel"]?.ToString() ?? "\u2014",
                PrimaryCode = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                IsActive = !string.Equals(dr["StatusCode"]?.ToString(), "SAVED", StringComparison.OrdinalIgnoreCase)
                           && !string.Equals(dr["StatusCode"]?.ToString(), "REJECTED", StringComparison.OrdinalIgnoreCase),
                HasPhoto = !string.IsNullOrWhiteSpace(dr["ApplicantImage"]?.ToString())
            };

            // Summary cards (MP-06: omit rows with no value)
            DateTime? dob = dr["DateofBirth"] == DBNull.Value ? null : Convert.ToDateTime(dr["DateofBirth"]);
            string dobAge = dob.HasValue
                ? $"{IstDateHelper.FormatDisplayDate(dob)}" + (dr["Age"] != DBNull.Value ? $" · {dr["Age"]} yrs" : "")
                : (dr["Age"] != DBNull.Value ? $"{dr["Age"]} yrs" : string.Empty);

            AddIfPresent(profile.MemberDetails, "Father / spouse", dr["FathersName"]?.ToString());
            AddIfPresent(profile.MemberDetails, "Date of birth · age", dobAge);
            AddIfPresent(profile.MemberDetails, "Sex", dr["GenderLabel"]?.ToString());
            AddIfPresent(profile.MemberDetails, "Caste / community", dr["CasteLabel"]?.ToString());
            AddIfPresent(profile.MemberDetails, "Sub-caste", dr["SubCasteLabel"]?.ToString());
            AddIfPresent(profile.MemberDetails, "Religion", dr["ReligionLabel"]?.ToString());
            AddIfPresent(profile.MemberDetails, "Aadhaar", BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), _options.Privacy.MaskAadhaar, ""));
            AddIfPresent(profile.MemberDetails, "Mobile", BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), _options.Privacy.MaskPhoneInReports, ""));
            AddIfPresent(profile.MemberDetails, "Alternate mobile", BeneficiaryPrivacyHelper.MaskMobile(dr["AlternateMobile"]?.ToString(), _options.Privacy.MaskPhoneInReports, ""));
            AddIfPresent(profile.MemberDetails, "Email", dr["EmalId"]?.ToString());
            AddIfPresent(profile.MemberDetails, "Occupation", dr["Occupation"]?.ToString());

            // Address details
            AddIfPresent(profile.AddressDetails, "District", dr["DistrictLabel"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Taluk", dr["TalukLabel"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Village / town", dr["Village"]?.ToString());
            string street = string.Join(", ", new[] { dr["Street1"]?.ToString(), dr["Street2"]?.ToString() }.Where(s => !string.IsNullOrWhiteSpace(s)));
            AddIfPresent(profile.AddressDetails, "Street", street);
            AddIfPresent(profile.AddressDetails, "Pincode", dr["Pincode"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Local body area", dr["LocalBody"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Block", dr["BlockLabel"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Village Panchayat", dr["VpLabel"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Corporation", dr["CorpLabel"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Municipality", dr["MuniLabel"]?.ToString());
            AddIfPresent(profile.AddressDetails, "Town Panchayat", dr["TpLabel"]?.ToString());

            // Application status card
            DateTime? created = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
            DateTime? submitted = dr["SubmittedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["SubmittedDate"]);
            AddIfPresent(profile.ApplicationStatusCard, "Current stage", dr["StatusName"]?.ToString());
            AddIfPresent(profile.ApplicationStatusCard, "Stage bucket", dr["StatusBucket"]?.ToString());
            AddIfPresent(profile.ApplicationStatusCard, "Scheme", dr["SchemeName"]?.ToString());
            AddIfPresent(profile.ApplicationStatusCard, "Registered on", created.HasValue ? IstDateHelper.FormatDisplayDate(created) : "");
            AddIfPresent(profile.ApplicationStatusCard, "Submitted on", submitted.HasValue ? IstDateHelper.FormatDisplayDate(submitted) : "");

            // Records & IDs
            AddIfPresent(profile.RecordsAndIds, "Application no.", dr["ApplicationNumber"]?.ToString());
            AddIfPresent(profile.RecordsAndIds, "Family / ration card", dr["FamilyCardNumber"]?.ToString());
            AddIfPresent(profile.RecordsAndIds, "Voter ID", dr["VoterId"]?.ToString());
            AddIfPresent(profile.RecordsAndIds, "TNCWWB card no.", dr["Tncwwb"]?.ToString());

            // Bank details (1 or N accounts)
            foreach (DataRow bdr in raw.BankTable.Rows)
            {
                AddIfPresent(profile.BankDetails, "Bank", bdr["BankName"]?.ToString());
                AddIfPresent(profile.BankDetails, "Branch", bdr["BranchName"]?.ToString());
                AddIfPresent(profile.BankDetails, "IFSC", bdr["IFSC"]?.ToString());
                AddIfPresent(profile.BankDetails, "Account number", BeneficiaryPrivacyHelper.MaskBankAccount(bdr["AccountNumber"]?.ToString(), _options.Privacy.MaskBankAccount, ""));
            }

            // Documents
            profile.TotalDocumentCount = raw.DocumentsTable.Rows.Count;
            foreach (DataRow ddr in raw.DocumentsTable.Rows)
            {
                string saved = ddr["SavedFileName"]?.ToString() ?? string.Empty;
                string orig = ddr["OriginalFileName"]?.ToString() ?? string.Empty;
                profile.Documents.Add(new ProfileDocumentDto
                {
                    DocId = Convert.ToInt32(ddr["Id"]),
                    MasterId = Convert.ToInt32(ddr["MasterId"]),
                    DocumentName = ddr["DocumentName"]?.ToString() ?? "Document",
                    OriginalFileName = orig,
                    SavedFileName = saved,
                    FileExtension = ddr["FileType"]?.ToString() ?? string.Empty,
                    IsRequired = Convert.ToInt32(ddr["IsRequired"]) == 1,
                    CanOpen = !string.IsNullOrWhiteSpace(saved)
                });
            }

            // Approval history lookup by MasterId
            var histLookup = new Dictionary<int, List<ProfileApprovalMoveDto>>();
            foreach (DataRow hdr in raw.ApprovalHistoryTable.Rows)
            {
                int mid = Convert.ToInt32(hdr["MasterId"]);
                if (!histLookup.TryGetValue(mid, out var list))
                {
                    list = new List<ProfileApprovalMoveDto>();
                    histLookup[mid] = list;
                }
                DateTime? hd = hdr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(hdr["CreatedDate"]);
                list.Add(new ProfileApprovalMoveDto
                {
                    Sequence = list.Count + 1,
                    FromStatus = hdr["StatusCodeFrom"]?.ToString() ?? "\u2014",
                    ToStatus = hdr["StatusCodeTo"]?.ToString() ?? "\u2014",
                    Verdict = hdr["Status"]?.ToString() ?? "",
                    DateDisplay = IstDateHelper.FormatDisplayDate(hd),
                    ByUser = string.IsNullOrWhiteSpace(hdr["ByUser"]?.ToString()) ? "\u2014" : hdr["ByUser"]!.ToString()!,
                    Reason = string.Join(" — ", new[] { hdr["Reason"]?.ToString(), hdr["ApprovalComment"]?.ToString() }.Where(s => !string.IsNullOrWhiteSpace(s))),
                    IsBulk = Convert.ToInt32(hdr["IsBulkApproval"]) == 1
                });
            }

            // Latest approval card from newest move
            var newestMove = histLookup.GetValueOrDefault(masterId)?.LastOrDefault();
            if (newestMove != null)
            {
                AddIfPresent(profile.ApprovedBy, "Action by", newestMove.ByUser);
                AddIfPresent(profile.ApprovedBy, "Verdict", newestMove.Verdict);
                AddIfPresent(profile.ApprovedBy, "Stage", $"{newestMove.FromStatus} \u2192 {newestMove.ToStatus}");
                AddIfPresent(profile.ApprovedBy, "Date", newestMove.DateDisplay);
            }

            // Applications filed
            var appliedSchemeIds = new HashSet<int>();
            foreach (DataRow adr in raw.ApplicationsTable.Rows)
            {
                int mid = Convert.ToInt32(adr["MasterId"]);
                int schId = adr["SchemeId"] == DBNull.Value ? 0 : Convert.ToInt32(adr["SchemeId"]);
                if (schId > 0) appliedSchemeIds.Add(schId);

                decimal? cost = adr["SchemeCost"] == DBNull.Value ? null : Convert.ToDecimal(adr["SchemeCost"]);
                DateTime? sub = adr["SubmittedDate"] == DBNull.Value
                    ? (adr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(adr["CreatedDate"]))
                    : Convert.ToDateTime(adr["SubmittedDate"]);

                profile.Applications.Add(new ProfileApplicationDto
                {
                    MasterId = mid,
                    SchemeId = schId,
                    SchemeName = adr["SchemeName"]?.ToString() ?? "\u2014",
                    SchemeNameTa = adr["SchemeNameTa"]?.ToString() ?? "",
                    GroupName = adr["GroupName"]?.ToString() ?? "Other",
                    ApplicationNumber = adr["ApplicationNumber"]?.ToString() ?? "\u2014",
                    IsDraft = Convert.ToInt32(adr["IsDraft"]) == 1,
                    StatusName = adr["StatusName"]?.ToString() ?? "Saved",
                    StatusCode = adr["StatusCode"]?.ToString() ?? "",
                    StatusBucket = adr["StatusBucket"]?.ToString() ?? "",
                    SchemeCost = cost,
                    SchemeCostDisplay = cost.HasValue ? $"₹{cost.Value:N0}" : "Not available",
                    SubmittedDisplay = IstDateHelper.FormatDisplayDate(sub),
                    ApprovalHistory = histLookup.GetValueOrDefault(mid) ?? new List<ProfileApprovalMoveDto>(),
                    Documents = mid == masterId ? profile.Documents : new List<ProfileDocumentDto>()
                });
            }

            // Evaluate scheme eligibility against master_schemeconfiguration
            var snapshot = new ApplicantProfileSnapshot
            {
                MasterId = masterId,
                ApplicantId = profile.ApplicantId,
                Age = dr["Age"] == DBNull.Value ? null : Convert.ToInt32(dr["Age"]),
                GenderId = dr["Gender"] == DBNull.Value ? null : Convert.ToInt32(dr["Gender"]),
                CasteId = dr["Caste"] == DBNull.Value ? null : Convert.ToInt32(dr["Caste"]),
                ReligionId = dr["Religion"] == DBNull.Value ? null : Convert.ToInt32(dr["Religion"]),
                DistrictId = dr["DistrictId"] == DBNull.Value ? null : Convert.ToInt32(dr["DistrictId"]),
                IsSanitaryWorker = dr["IsSanitaryworker"] != DBNull.Value && Convert.ToBoolean(dr["IsSanitaryworker"]),
                AppliedSchemeIds = appliedSchemeIds
            };

            var rules = _dal.GetSchemeCatalogueRules(_options.SchemeOverrides);
            var evalDate = IstDateHelper.TodayIst();
            foreach (var rule in rules)
            {
                var (ok, reason) = EvaluateEligibility(rule, snapshot, evalDate);
                var item = new ProfileSchemeEligibilityDto
                {
                    SchemeId = rule.SchemeId,
                    SchemeName = rule.SchemeName,
                    SchemeNameTa = rule.SchemeNameTa,
                    GroupName = rule.GroupName,
                    AgeRange = FormatAgeRange(rule.MinimumAge, rule.MaximumAge),
                    HasRule = rule.HasRule,
                    IsEligible = ok,
                    FailureReason = reason,
                    CriteriaSummary = BuildCriteriaList(rule)
                };

                if (ok) profile.EligibleSchemes.Add(item);
                else profile.OtherSchemes.Add(item);
            }

            return profile;
        }

        public async Task<SchemeCatalogueResponse> GetSchemeCatalogueAsync(ConsoleOfficerScope scope, SchemeCatalogueFilterRequest filter, string? jobId = null)
        {
            var rules = _dal.GetSchemeCatalogueRules(_options.SchemeOverrides);
            if (!scope.IsUnrestrictedSchemes && scope.SchemeIds.Count > 0)
                rules = rules.Where(r => scope.SchemeIds.Contains(r.SchemeId)).ToList();

            string cacheKey = BuildCatalogueCacheKey(scope, filter);
            if (_cache.TryGetValue(cacheKey, out SchemeCatalogueResponse? cached) && cached != null)
                return cached;

            string activeJobId = !string.IsNullOrWhiteSpace(jobId) ? jobId : cacheKey;
            var job = ActiveJobs.GetOrAdd(activeJobId, _ => new AsyncJobEntry
            {
                ProgressText = "Counting applications and eligibility for these filters\u2026",
                Task = Task.Run<object>(() => ComputeCatalogueResponse(rules, scope, filter, cacheKey))
            });

            if (job.Task != null)
            {
                // Initial wait up to 15s (SCR-09 / NFR-05); if polling with existing jobId, wait only 1s
                int waitMs = string.IsNullOrWhiteSpace(jobId) ? 15000 : 1000;
                var completed = await Task.WhenAny(job.Task, Task.Delay(waitMs));
                if (completed == job.Task)
                {
                    ActiveJobs.TryRemove(activeJobId, out _);
                    return (SchemeCatalogueResponse)await job.Task;
                }
            }

            return new SchemeCatalogueResponse
            {
                Ready = false,
                JobId = activeJobId,
                ProgressText = job.ProgressText,
                PeriodNote = BuildPeriodNote(filter)
            };
        }

        private SchemeCatalogueResponse ComputeCatalogueResponse(List<SchemeRuleRow> rules, ConsoleOfficerScope scope, SchemeCatalogueFilterRequest filter, string cacheKey)
        {
            var aggregates = _dal.GetSchemeCatalogueAggregates(scope, filter);
            var snapshots = _dal.GetApplicantSnapshotsForEligibility(scope, filter);
            var evalDate = IstDateHelper.TodayIst();

            var items = new List<SchemeCatalogueItemDto>(rules.Count);
            foreach (var r in rules)
            {
                aggregates.TryGetValue(r.SchemeId, out var agg);
                int eligibleCount = 0;
                if (r.HasRule && r.RuleActive)
                {
                    foreach (var snap in snapshots)
                    {
                        if (EvaluateEligibility(r, snap, evalDate).IsEligible)
                            eligibleCount++;
                    }
                }

                items.Add(new SchemeCatalogueItemDto
                {
                    SchemeId = r.SchemeId,
                    SchemeCode = r.SchemeCode,
                    SchemeName = r.SchemeName,
                    SchemeNameTa = r.SchemeNameTa,
                    GroupCode = r.GroupCode,
                    GroupName = r.GroupName,
                    GroupNameTa = r.GroupNameTa,
                    AgeRange = FormatAgeRange(r.MinimumAge, r.MaximumAge),
                    AmountRange = !string.IsNullOrWhiteSpace(r.AmountAvail)
                        ? r.AmountAvail
                        : (r.SubsidyPerScheme.HasValue && r.SubsidyPerScheme > 0 ? $"{r.SubsidyPerScheme.Value:N0}" : "\u2014"),
                    HasCommunityCost = r.HasCommunityCost,
                    RuleStatus = !r.HasRule ? "No rule recorded" : (r.RuleActive ? "Active" : "Inactive"),
                    AppliedCount = agg?.AppliedCount ?? 0,
                    ApprovedCount = agg?.ApprovedCount ?? 0,
                    FundReleasedAmount = agg?.FundReleasedAmount ?? 0,
                    FundReleasedCount = agg?.FundReleasedCount ?? 0,
                    PaymentPendingCount = agg?.PaymentPendingCount ?? 0,
                    FundToBeReleasedAmount = agg?.FundToBeReleasedAmount ?? 0,
                    PendingNoAmountCount = agg?.PendingNoAmountCount ?? 0,
                    EligibleCount = eligibleCount
                });
            }

            var groups = items
                .GroupBy(i => new { i.GroupCode, i.GroupName, i.GroupNameTa })
                .Select(g => new SchemeGroupDto
                {
                    GroupCode = g.Key.GroupCode,
                    GroupName = g.Key.GroupName,
                    GroupNameTa = g.Key.GroupNameTa,
                    Schemes = g.OrderBy(s => s.SchemeName).ToList()
                })
                .OrderBy(g => g.GroupName == "Other" ? "zzzz" : g.GroupName)
                .ToList();

            var response = new SchemeCatalogueResponse
            {
                Groups = groups,
                PeriodNote = BuildPeriodNote(filter),
                Ready = true
            };

            _cache.Set(cacheKey, response, TimeSpan.FromMinutes(Math.Max(1, _options.CatalogCacheMinutes)));
            return response;
        }

        public CommunitySubsidyMatrixDto GetCommunitySubsidyMatrix(int schemeId)
            => _dal.GetCommunitySubsidyMatrix(schemeId);

        public SchemeDrillDownResponse GetSchemeDrillDown(SchemeDrillDownRequest req, ConsoleOfficerScope scope)
        {
            var rule = _dal.GetSchemeCatalogueRules(_options.SchemeOverrides).FirstOrDefault(r => r.SchemeId == req.SchemeId);
            if (rule == null)
                return new SchemeDrillDownResponse { SchemeId = req.SchemeId, SchemeName = "Unknown scheme" };

            var applied = _dal.GetSchemeDrillDownApplied(req, scope, _options.Privacy);

            // Compute eligible candidates matching rule
            var filter = new SchemeCatalogueFilterRequest
            {
                FinancialYears = req.FinancialYears,
                FromDate = req.FromDate,
                ToDate = req.ToDate,
                Districts = req.Districts,
                GenderIds = req.GenderIds
            };
            var snapshots = _dal.GetApplicantSnapshotsForEligibility(scope, filter);
            var evalDate = IstDateHelper.TodayIst();
            var eligibleMasterIds = new List<int>();
            if (rule.HasRule && rule.RuleActive)
            {
                foreach (var snap in snapshots)
                {
                    if (req.CommunityIds != null && req.CommunityIds.Count > 0 && (!snap.CasteId.HasValue || !req.CommunityIds.Contains(snap.CasteId.Value)))
                        continue;
                    if (EvaluateEligibility(rule, snap, evalDate).IsEligible)
                        eligibleMasterIds.Add(snap.MasterId);
                }
            }

            if (string.Equals(req.Kind, "eligible", StringComparison.OrdinalIgnoreCase))
            {
                int pageSize = Math.Clamp(req.PageSize, 10, 500);
                int page = Math.Max(1, req.Page);
                var pageIds = eligibleMasterIds.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                var items = _dal.GetSchemeDrillDownCandidates(pageIds, _options.Privacy);

                if (!string.IsNullOrWhiteSpace(req.Query))
                {
                    string q = req.Query.Trim();
                    items = items.Where(i =>
                        i.MemberName.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || i.District.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || i.Aadhaar.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || i.Mobile.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                return new SchemeDrillDownResponse
                {
                    SchemeId = rule.SchemeId,
                    SchemeName = rule.SchemeName,
                    SchemeNameTa = rule.SchemeNameTa,
                    GroupName = rule.GroupName,
                    RuleStatus = !rule.HasRule ? "No rule recorded" : (rule.RuleActive ? "Active" : "Inactive"),
                    AppliedTotal = applied.AppliedTotal,
                    EligibleTotal = eligibleMasterIds.Count,
                    TotalCount = eligibleMasterIds.Count,
                    Page = page,
                    PageSize = pageSize,
                    Items = items
                };
            }

            applied.SchemeName = rule.SchemeName;
            applied.SchemeNameTa = rule.SchemeNameTa;
            applied.GroupName = rule.GroupName;
            applied.RuleStatus = !rule.HasRule ? "No rule recorded" : (rule.RuleActive ? "Active" : "Inactive");
            applied.EligibleTotal = eligibleMasterIds.Count;
            return applied;
        }

        public List<SummaryReportDefinitionDto> GetSummaryReportCatalogue() => SummaryCatalogue;

        public async Task<SummaryReportResultResponse> RunSummaryReportAsync(SummaryReportRunRequest req, ConsoleOfficerScope scope, string? jobId = null, bool bypassWait = false)
        {
            var def = SummaryCatalogue.FirstOrDefault(r => string.Equals(r.Key, req.ReportKey, StringComparison.OrdinalIgnoreCase));
            if (def == null)
                return new SummaryReportResultResponse { ReportKey = req.ReportKey, Title = "Unknown report", StatusMessage = "Report definition not found." };

            string cacheKey = BuildSummaryCacheKey(req, scope);
            if (_cache.TryGetValue(cacheKey, out SummaryReportResultResponse? cached) && cached != null)
                return cached;

            if (bypassWait)
                return ExecuteSummaryReportInternal(def, req, scope, cacheKey);

            string activeJobId = !string.IsNullOrWhiteSpace(jobId) ? jobId : cacheKey;
            var job = ActiveJobs.GetOrAdd(activeJobId, _ => new AsyncJobEntry
            {
                ProgressText = "Preparing summary report\u2026",
                Task = Task.Run<object>(() => ExecuteSummaryReportInternal(def, req, scope, cacheKey))
            });

            if (job.Task != null)
            {
                int waitMs = string.IsNullOrWhiteSpace(jobId) ? 15000 : 1000;
                var completed = await Task.WhenAny(job.Task, Task.Delay(waitMs));
                if (completed == job.Task)
                {
                    ActiveJobs.TryRemove(activeJobId, out _);
                    return (SummaryReportResultResponse)await job.Task;
                }
            }

            return new SummaryReportResultResponse
            {
                ReportKey = def.Key,
                Title = def.Title,
                Ready = false,
                JobId = activeJobId,
                StatusMessage = "Loading the registry\u2026"
            };
        }

        private SummaryReportResultResponse ExecuteSummaryReportInternal(SummaryReportDefinitionDto def, SummaryReportRunRequest req, ConsoleOfficerScope scope, string cacheKey)
        {
            var prms = new List<MySqlParameter>();
            bool ignoreMem = string.Equals(def.Key, "active_vs_inactive", StringComparison.OrdinalIgnoreCase);
            string where = _dal.BuildSummaryPopulationWhere(req, scope, prms, ignoreMem);

            var resp = new SummaryReportResultResponse
            {
                ReportKey = def.Key,
                Title = def.Title,
                Footnote = def.Footnote,
                PeriodBasis = BuildSummaryBasis(req),
                GeneratedAtIst = IstDateHelper.FormatExportTimestampIst(),
                Ready = true
            };

            string sql;
            switch (def.Key)
            {
                case "district_counts":
                    resp.Columns = new() { "District", "Applications", "Approved", "Pending", "Rejected", "First Applied", "Last Applied" };
                    sql = $@"
                        SELECT IFNULL(dv.Value, 'Without district') AS Label,
                               COUNT(*) AS Total,
                               SUM(CASE WHEN IFNULL(sg.BucketCode,'') IN ('APPROVED','COMPLETED') OR IFNULL(sm.StatusCode,'') IN ('APPROVED','SANCTIONED','SUBSIDYRELEASED','LOANDISBURSED') THEN 1 ELSE 0 END) AS Approved,
                               SUM(CASE WHEN IFNULL(sm.StatusCode,'') <> 'REJECTED' AND IFNULL(sg.BucketCode,'') NOT IN ('APPROVED','COMPLETED','REJECTED') AND IFNULL(sm.StatusCode,'') NOT IN ('APPROVED','SANCTIONED','SUBSIDYRELEASED','LOANDISBURSED') THEN 1 ELSE 0 END) AS Pending,
                               SUM(CASE WHEN IFNULL(sm.StatusCode,'') = 'REJECTED' OR IFNULL(sg.BucketCode,'') = 'REJECTED' THEN 1 ELSE 0 END) AS Rejected,
                               MIN(sm.CreatedDate) AS FirstDt, MAX(sm.CreatedDate) AS LastDt
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN master_configuration_values dv ON dv.Id = gd.DistrictId
                        LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                        {where}
                        GROUP BY IFNULL(dv.Value, 'Without district')
                        ORDER BY Total DESC;";
                    FillAggregatedRows(resp, _dal.ExecuteSummaryQuery(sql, prms), hasDates: true);
                    break;

                case "monthly_approvals":
                case "registrations_by_month":
                    resp.Columns = new() { "Month", "Applications", "Approved", "Pending", "Rejected", "Approval Rate (%)" };
                    sql = $@"
                        SELECT DATE_FORMAT(sm.CreatedDate, '%Y-%m') AS Label,
                               COUNT(*) AS Total,
                               SUM(CASE WHEN IFNULL(sg.BucketCode,'') IN ('APPROVED','COMPLETED') OR IFNULL(sm.StatusCode,'') IN ('APPROVED','SANCTIONED','SUBSIDYRELEASED','LOANDISBURSED') THEN 1 ELSE 0 END) AS Approved,
                               SUM(CASE WHEN IFNULL(sm.StatusCode,'') <> 'REJECTED' AND IFNULL(sg.BucketCode,'') NOT IN ('APPROVED','COMPLETED','REJECTED') AND IFNULL(sm.StatusCode,'') NOT IN ('APPROVED','SANCTIONED','SUBSIDYRELEASED','LOANDISBURSED') THEN 1 ELSE 0 END) AS Pending,
                               SUM(CASE WHEN IFNULL(sm.StatusCode,'') = 'REJECTED' OR IFNULL(sg.BucketCode,'') = 'REJECTED' THEN 1 ELSE 0 END) AS Rejected
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                        {where}
                        GROUP BY DATE_FORMAT(sm.CreatedDate, '%Y-%m')
                        ORDER BY Label DESC;";
                    foreach (DataRow dr in _dal.ExecuteSummaryQuery(sql, prms).Rows)
                    {
                        int tot = Convert.ToInt32(dr["Total"]);
                        int app = Convert.ToInt32(dr["Approved"]);
                        int pen = Convert.ToInt32(dr["Pending"]);
                        int rej = Convert.ToInt32(dr["Rejected"]);
                        double rate = tot > 0 ? Math.Round(app * 100.0 / tot, 1) : 0.0;
                        resp.Rows.Add(new() { dr["Label"]?.ToString() ?? "\u2014", tot.ToString(), app.ToString(), pen.ToString(), rej.ToString(), $"{rate:0.0}%" });
                        resp.PrimaryCount += tot;
                    }
                    break;

                case "registrations_by_day":
                    resp.Columns = new() { "Day", "Applications", "Submitted", "Draft (Saved)", "With Aadhaar" };
                    sql = $@"
                        SELECT DATE_FORMAT(sm.CreatedDate, '%Y-%m-%d') AS DayLabel,
                               COUNT(*) AS Total,
                               SUM(CASE WHEN IFNULL(sm.StatusCode,'SAVED') <> 'SAVED' THEN 1 ELSE 0 END) AS Submitted,
                               SUM(CASE WHEN IFNULL(sm.StatusCode,'SAVED') = 'SAVED' THEN 1 ELSE 0 END) AS Drafts,
                               SUM(CASE WHEN CHAR_LENGTH(REPLACE(IFNULL(gd.AadharNumber,''),' ','')) = 12 THEN 1 ELSE 0 END) AS WithAadhaar
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        {where}
                        GROUP BY DATE_FORMAT(sm.CreatedDate, '%Y-%m-%d')
                        ORDER BY DayLabel DESC
                        LIMIT 366;";
                    foreach (DataRow dr in _dal.ExecuteSummaryQuery(sql, prms).Rows)
                    {
                        int tot = Convert.ToInt32(dr["Total"]);
                        resp.Rows.Add(new() { dr["DayLabel"]?.ToString() ?? "\u2014", tot.ToString(), dr["Submitted"].ToString() ?? "0", dr["Drafts"].ToString() ?? "0", dr["WithAadhaar"].ToString() ?? "0" });
                        resp.PrimaryCount += tot;
                    }
                    break;

                case "eligible_by_scheme":
                    resp.Columns = new() { "Scheme", "Group", "Eligible Beneficiaries", "Share (%)" };
                    var catFilter = new SchemeCatalogueFilterRequest
                    {
                        FinancialYears = req.FinancialYear.HasValue ? new List<int> { req.FinancialYear.Value } : null,
                        FromDate = req.FromDate,
                        ToDate = req.ToDate,
                        Districts = req.Districts
                    };
                    var rules = _dal.GetSchemeCatalogueRules(_options.SchemeOverrides);
                    var snaps = _dal.GetApplicantSnapshotsForEligibility(scope, catFilter);
                    int popCount = Math.Max(1, snaps.Count);
                    var today = IstDateHelper.TodayIst();
                    foreach (var r in rules)
                    {
                        int elig = r.HasRule && r.RuleActive ? snaps.Count(s => EvaluateEligibility(r, s, today).IsEligible) : 0;
                        double share = Math.Round(elig * 100.0 / popCount, 1);
                        resp.Rows.Add(new() { r.SchemeName, r.GroupName, elig.ToString(), $"{share:0.0}%" });
                    }
                    resp.PrimaryCount = snaps.Count;
                    break;

                case "status_bucket_counts":
                case "approval_status_counts":
                    string grpExpr = def.Key == "status_bucket_counts"
                        ? "IFNULL(sg.BucketName, 'Unmapped')"
                        : "IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved'))";
                    resp.Columns = new() { "Status", "Applications", "Share (%)", "First Applied", "Last Applied" };
                    sql = $@"
                        SELECT {grpExpr} AS Label, COUNT(*) AS Total, MIN(sm.CreatedDate) AS FirstDt, MAX(sm.CreatedDate) AS LastDt
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                        LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                        {where}
                        GROUP BY {grpExpr}
                        ORDER BY Total DESC;";
                    FillShareRows(resp, _dal.ExecuteSummaryQuery(sql, prms));
                    break;

                case "duplicate_aadhaar":
                    resp.Columns = new() { "Aadhaar", "Applications", "Sample Names", "Districts" };
                    sql = $@"
                        SELECT REPLACE(TRIM(gd.AadharNumber),' ','') AS NormVal,
                               COUNT(*) AS Total,
                               GROUP_CONCAT(DISTINCT TRIM(CONCAT(IFNULL(gd.FirstName,''),' ',IFNULL(gd.LastName,''))) SEPARATOR ', ') AS Names,
                               GROUP_CONCAT(DISTINCT IFNULL(dv.Value, 'Without district') SEPARATOR ', ') AS Districts
                        FROM scheme_masterdetails sm
                        INNER JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN master_configuration_values dv ON dv.Id = gd.DistrictId
                        {where}
                          AND CHAR_LENGTH(REPLACE(TRIM(gd.AadharNumber),' ','')) = 12
                        GROUP BY REPLACE(TRIM(gd.AadharNumber),' ','')
                        HAVING COUNT(*) > 1
                        ORDER BY Total DESC;";
                    foreach (DataRow dr in _dal.ExecuteSummaryQuery(sql, prms).Rows)
                    {
                        int tot = Convert.ToInt32(dr["Total"]);
                        string aad = BeneficiaryPrivacyHelper.MaskAadhaar(dr["NormVal"]?.ToString(), _options.Privacy.MaskAadhaar);
                        resp.Rows.Add(new() { aad, tot.ToString(), TruncateCsv(dr["Names"]?.ToString(), 6), TruncateCsv(dr["Districts"]?.ToString(), 4) });
                        resp.PrimaryCount += tot;
                    }
                    break;

                case "duplicate_mobile":
                    resp.Columns = new() { "Mobile", "Applications", "Sample Names", "Districts" };
                    sql = $@"
                        SELECT RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile),' ',''),'-',''), 10) AS NormVal,
                               COUNT(*) AS Total,
                               GROUP_CONCAT(DISTINCT TRIM(CONCAT(IFNULL(gd.FirstName,''),' ',IFNULL(gd.LastName,''))) SEPARATOR ', ') AS Names,
                               GROUP_CONCAT(DISTINCT IFNULL(dv.Value, 'Without district') SEPARATOR ', ') AS Districts
                        FROM scheme_masterdetails sm
                        INNER JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN master_configuration_values dv ON dv.Id = gd.DistrictId
                        {where}
                          AND CHAR_LENGTH(RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile),' ',''),'-',''), 10)) = 10
                        GROUP BY RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile),' ',''),'-',''), 10)
                        HAVING COUNT(*) > 1
                        ORDER BY Total DESC;";
                    foreach (DataRow dr in _dal.ExecuteSummaryQuery(sql, prms).Rows)
                    {
                        int tot = Convert.ToInt32(dr["Total"]);
                        string mob = BeneficiaryPrivacyHelper.MaskMobile(dr["NormVal"]?.ToString(), _options.Privacy.MaskPhoneInReports);
                        resp.Rows.Add(new() { mob, tot.ToString(), TruncateCsv(dr["Names"]?.ToString(), 6), TruncateCsv(dr["Districts"]?.ToString(), 4) });
                        resp.PrimaryCount += tot;
                    }
                    break;

                case "missing_aadhaar":
                    resp.Columns = new() { "Name", "Application No.", "District", "Mobile", "Status", "Applied On" };
                    sql = $@"
                        SELECT TRIM(CONCAT(IFNULL(gd.FirstName,''),' ',IFNULL(gd.LastName,''))) AS MemberName,
                               IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber,'\u2014')) AS AppNo,
                               IFNULL(dv.Value, 'Without district') AS District,
                               gd.Mobile,
                               IFNULL(st.StatusName, IFNULL(sm.StatusCode,'Saved')) AS StatusName,
                               sm.CreatedDate
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN master_configuration_values dv ON dv.Id = gd.DistrictId
                        LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                        {where}
                          AND CHAR_LENGTH(REPLACE(TRIM(IFNULL(gd.AadharNumber,'')),' ','')) <> 12
                        ORDER BY sm.CreatedDate DESC
                        LIMIT 5000;";
                    foreach (DataRow dr in _dal.ExecuteSummaryQuery(sql, prms).Rows)
                    {
                        DateTime? dt = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
                        resp.Rows.Add(new()
                        {
                            dr["MemberName"]?.ToString() ?? "\u2014",
                            dr["AppNo"]?.ToString() ?? "\u2014",
                            dr["District"]?.ToString() ?? "\u2014",
                            BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), _options.Privacy.MaskPhoneInReports),
                            dr["StatusName"]?.ToString() ?? "\u2014",
                            IstDateHelper.FormatDisplayDate(dt)
                        });
                    }
                    resp.PrimaryCount = resp.Rows.Count;
                    break;

                case "registered_detailed":
                    resp.Columns = new() { "Name", "Application No.", "Aadhaar", "Age", "District", "Scheme", "Stage", "Applied On" };
                    sql = $@"
                        SELECT TRIM(CONCAT(IFNULL(gd.FirstName,''),' ',IFNULL(gd.LastName,''))) AS MemberName,
                               IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber,'\u2014')) AS AppNo,
                               gd.AadharNumber, gd.Age,
                               IFNULL(dv.Value, 'Without district') AS District,
                               sm.SchemeName,
                               IFNULL(st.StatusName, IFNULL(sm.StatusCode,'Saved')) AS StatusName,
                               sm.CreatedDate
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN master_configuration_values dv ON dv.Id = gd.DistrictId
                        LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                        {where}
                        ORDER BY sm.CreatedDate DESC
                        LIMIT 5000;";
                    foreach (DataRow dr in _dal.ExecuteSummaryQuery(sql, prms).Rows)
                    {
                        DateTime? dt = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
                        resp.Rows.Add(new()
                        {
                            dr["MemberName"]?.ToString() ?? "\u2014",
                            dr["AppNo"]?.ToString() ?? "\u2014",
                            BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), _options.Privacy.MaskAadhaar),
                            dr["Age"] == DBNull.Value ? "\u2014" : dr["Age"].ToString()!,
                            dr["District"]?.ToString() ?? "\u2014",
                            dr["SchemeName"]?.ToString() ?? "\u2014",
                            dr["StatusName"]?.ToString() ?? "\u2014",
                            IstDateHelper.FormatDisplayDate(dt)
                        });
                    }
                    resp.PrimaryCount = resp.Rows.Count;
                    break;

                case "by_district":
                case "by_gender":
                    string joinCol = def.Key == "by_district" ? "gd.DistrictId" : "gd.Gender";
                    string fallbackLabel = def.Key == "by_district" ? "Without district" : "Not recorded";
                    resp.Columns = new() { "Label", "Applications", "Share (%)", "First Applied", "Last Applied" };
                    sql = $@"
                        SELECT IFNULL(cv.Value, @pFallback) AS Label, COUNT(*) AS Total, MIN(sm.CreatedDate) AS FirstDt, MAX(sm.CreatedDate) AS LastDt
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        LEFT JOIN master_configuration_values cv ON cv.Id = {joinCol}
                        {where}
                        GROUP BY IFNULL(cv.Value, @pFallback)
                        ORDER BY Total DESC;";
                    prms.Add(new MySqlParameter("@pFallback", fallbackLabel));
                    FillShareRows(resp, _dal.ExecuteSummaryQuery(sql, prms));
                    break;

                case "by_age_band":
                    resp.Columns = new() { "Age Band", "Applications", "Share (%)", "First Applied", "Last Applied" };
                    sql = $@"
                        SELECT CASE
                            WHEN gd.Age IS NULL OR gd.Age <= 0 THEN 'Date of birth / age not readable'
                            WHEN gd.Age < 18 THEN 'Under 18'
                            WHEN gd.Age BETWEEN 18 AND 25 THEN '18\u201325'
                            WHEN gd.Age BETWEEN 26 AND 35 THEN '26\u201335'
                            WHEN gd.Age BETWEEN 36 AND 45 THEN '36\u201345'
                            WHEN gd.Age BETWEEN 46 AND 60 THEN '46\u201360'
                            ELSE 'Over 60'
                        END AS Label, COUNT(*) AS Total, MIN(sm.CreatedDate) AS FirstDt, MAX(sm.CreatedDate) AS LastDt
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        {where}
                        GROUP BY Label
                        ORDER BY Total DESC;";
                    FillShareRows(resp, _dal.ExecuteSummaryQuery(sql, prms));
                    break;

                case "active_vs_inactive":
                    resp.Columns = new() { "State", "Applications", "Share (%)", "First Applied", "Last Applied" };
                    sql = $@"
                        SELECT CASE WHEN IFNULL(sm.StatusCode,'SAVED') IN ('SAVED','REJECTED') THEN 'Inactive (Saved / Rejected)' ELSE 'Active' END AS Label,
                               COUNT(*) AS Total, MIN(sm.CreatedDate) AS FirstDt, MAX(sm.CreatedDate) AS LastDt
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        {where}
                        GROUP BY Label
                        ORDER BY Total DESC;";
                    FillShareRows(resp, _dal.ExecuteSummaryQuery(sql, prms));
                    break;

                case "verification_summary":
                    resp.Columns = new() { "Metric", "Applications", "Share (%)" };
                    sql = $@"
                        SELECT COUNT(*) AS Total,
                               SUM(CASE WHEN CHAR_LENGTH(REPLACE(TRIM(IFNULL(gd.AadharNumber,'')),' ','')) = 12 THEN 1 ELSE 0 END) AS WithAadhaar,
                               SUM(CASE WHEN CHAR_LENGTH(REPLACE(TRIM(IFNULL(gd.AadharNumber,'')),' ','')) <> 12 AND CHAR_LENGTH(RIGHT(REPLACE(REPLACE(TRIM(IFNULL(gd.Mobile,'')),' ',''),'-',''),10)) = 10 THEN 1 ELSE 0 END) AS PhoneOnly,
                               SUM(CASE WHEN IFNULL(TRIM(gd.FamilyCardNumber),'') <> '' THEN 1 ELSE 0 END) AS WithRationCard,
                               SUM(CASE WHEN IFNULL(TRIM(gd.Tncwwb),'') <> '' THEN 1 ELSE 0 END) AS WithTncwwb,
                               SUM(CASE WHEN CHAR_LENGTH(REPLACE(TRIM(IFNULL(gd.AadharNumber,'')),' ','')) <> 12 THEN 1 ELSE 0 END) AS NoAadhaar
                        FROM scheme_masterdetails sm
                        LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                        {where};";
                    var vdt = _dal.ExecuteSummaryQuery(sql, prms);
                    if (vdt.Rows.Count > 0)
                    {
                        var vdr = vdt.Rows[0];
                        int tot = Convert.ToInt32(vdr["Total"]);
                        int denom = Math.Max(1, tot);
                        resp.PrimaryCount = tot;
                        AddVerificationRow(resp, "With valid 12-digit Aadhaar", Convert.ToInt32(vdr["WithAadhaar"]), denom);
                        AddVerificationRow(resp, "Phone only (no valid Aadhaar)", Convert.ToInt32(vdr["PhoneOnly"]), denom);
                        AddVerificationRow(resp, "With ration / family card", Convert.ToInt32(vdr["WithRationCard"]), denom);
                        AddVerificationRow(resp, "With TNCWWB card number", Convert.ToInt32(vdr["WithTncwwb"]), denom);
                        AddVerificationRow(resp, "No valid Aadhaar", Convert.ToInt32(vdr["NoAadhaar"]), denom);
                    }
                    break;
            }

            _cache.Set(cacheKey, resp, TimeSpan.FromMinutes(Math.Max(1, _options.ReportCacheMinutes)));
            return resp;
        }

        public DetailedReportPagedResponse<DetailedMemberReportRowDto> GetDetailedMemberReport(DetailedReportRequest req, ConsoleOfficerScope scope, bool forExport = false)
            => _dal.GetDetailedMemberReport(req, scope, _options.Privacy, forExport);

        public DetailedReportPagedResponse<DetailedSchemeReportRowDto> GetDetailedSchemeReport(DetailedReportRequest req, ConsoleOfficerScope scope, bool forExport = false)
            => _dal.GetDetailedSchemeReport(req, scope, _options.Privacy, forExport);

        public (string SavedFileName, string FileExtension, string OriginalFileName)? GetAuthorizedDocument(int masterId, int docId, ConsoleOfficerScope scope)
            => _dal.GetAuthorizedDocument(masterId, docId, scope);

        public (string SavedFileName, string FileExtension)? GetAuthorizedApplicantPhoto(int masterId, ConsoleOfficerScope scope)
            => _dal.GetAuthorizedApplicantPhoto(masterId, scope);

        public static (bool IsEligible, string FailureReason) EvaluateEligibility(SchemeRuleRow rule, ApplicantProfileSnapshot applicant, DateTime todayIst)
        {
            if (!rule.HasRule)
                return (false, "No eligibility rule is recorded for this scheme.");
            if (!rule.RuleActive)
                return (false, "The scheme rule is not active.");
            if (rule.FinancialYearFrom.HasValue && todayIst < rule.FinancialYearFrom.Value.Date)
                return (false, $"Scheme rule opens on {IstDateHelper.FormatDisplayDate(rule.FinancialYearFrom)}.");
            if (rule.FinancialYearTo.HasValue && rule.FinancialYearTo.Value.Year > 1900 && todayIst > rule.FinancialYearTo.Value.Date)
                return (false, $"Scheme rule closed on {IstDateHelper.FormatDisplayDate(rule.FinancialYearTo)}.");
            if (rule.CannotAvailTwice && applicant.AppliedSchemeIds.Contains(rule.SchemeId))
                return (false, "Already applied for, and this scheme cannot be availed twice.");
            if (rule.IsSanitaryOnly && !applicant.IsSanitaryWorker)
                return (false, "Restricted to sanitary workers.");

            if (rule.DistrictIds.Count > 0)
            {
                if (!applicant.DistrictId.HasValue || !rule.DistrictIds.Contains(applicant.DistrictId.Value))
                    return (false, "The scheme does not cover this district.");
            }
            if (rule.CasteIds.Count > 0)
            {
                if (!applicant.CasteId.HasValue || !rule.CasteIds.Contains(applicant.CasteId.Value))
                    return (false, "Applicant caste/community does not match rule criteria.");
            }
            if (rule.ReligionIds.Count > 0)
            {
                if (!applicant.ReligionId.HasValue || !rule.ReligionIds.Contains(applicant.ReligionId.Value))
                    return (false, "Applicant religion does not match rule criteria.");
            }
            if (rule.GenderIds.Count > 0)
            {
                if (!applicant.GenderId.HasValue || !rule.GenderIds.Contains(applicant.GenderId.Value))
                    return (false, "Applicant gender does not match rule criteria.");
            }
            if (rule.MinimumAge > 0 || rule.MaximumAge > 0)
            {
                if (!applicant.Age.HasValue)
                    return (false, "Age is not recorded.");
                if (rule.MinimumAge > 0 && applicant.Age.Value < rule.MinimumAge)
                    return (false, $"The applicant is {applicant.Age}, below minimum age {rule.MinimumAge}.");
                if (rule.MaximumAge > 0 && applicant.Age.Value > rule.MaximumAge)
                    return (false, $"The applicant is {applicant.Age}, above maximum age {rule.MaximumAge}.");
            }

            return (true, string.Empty);
        }

        private static string FormatAgeRange(int minAge, int maxAge)
        {
            if (minAge <= 0 && maxAge <= 0) return "\u2014";
            if (minAge > 0 && maxAge > 0) return $"{minAge}\u2013{maxAge}";
            if (minAge > 0) return $"{minAge}+";
            return $"\u2264{maxAge}";
        }

        private static List<string> BuildCriteriaList(SchemeRuleRow rule)
        {
            var list = new List<string>();
            if (rule.MinimumAge > 0 || rule.MaximumAge > 0) list.Add($"Age: {FormatAgeRange(rule.MinimumAge, rule.MaximumAge)}");
            if (rule.DistrictIds.Count > 0) list.Add($"Districts: {rule.DistrictIds.Count} configured");
            if (rule.CasteIds.Count > 0) list.Add($"Caste/Community: {rule.CasteIds.Count} configured");
            if (rule.GenderIds.Count > 0) list.Add($"Gender: {rule.GenderIds.Count} configured");
            if (rule.IsSanitaryOnly) list.Add("Sanitary workers only");
            if (rule.CannotAvailTwice) list.Add("Single availment only");
            return list;
        }

        private static void AddIfPresent(List<ProfileFieldDto> target, string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                target.Add(new ProfileFieldDto { Label = label, Value = value.Trim() });
        }

        private static void FillAggregatedRows(SummaryReportResultResponse resp, DataTable dt, bool hasDates)
        {
            foreach (DataRow dr in dt.Rows)
            {
                int tot = Convert.ToInt32(dr["Total"]);
                resp.PrimaryCount += tot;
                var row = new List<string>
                {
                    dr["Label"]?.ToString() ?? "\u2014",
                    tot.ToString(),
                    dr["Approved"].ToString() ?? "0",
                    dr["Pending"].ToString() ?? "0",
                    dr["Rejected"].ToString() ?? "0"
                };
                if (hasDates)
                {
                    DateTime? f = dr["FirstDt"] == DBNull.Value ? null : Convert.ToDateTime(dr["FirstDt"]);
                    DateTime? l = dr["LastDt"] == DBNull.Value ? null : Convert.ToDateTime(dr["LastDt"]);
                    row.Add(IstDateHelper.FormatDisplayDate(f));
                    row.Add(IstDateHelper.FormatDisplayDate(l));
                }
                resp.Rows.Add(row);
            }
        }

        private static void FillShareRows(SummaryReportResultResponse resp, DataTable dt)
        {
            int grandTotal = dt.Rows.Cast<DataRow>().Sum(r => Convert.ToInt32(r["Total"]));
            resp.PrimaryCount = grandTotal;
            int denom = Math.Max(1, grandTotal);
            foreach (DataRow dr in dt.Rows)
            {
                int tot = Convert.ToInt32(dr["Total"]);
                double share = Math.Round(tot * 100.0 / denom, 1);
                DateTime? f = dr["FirstDt"] == DBNull.Value ? null : Convert.ToDateTime(dr["FirstDt"]);
                DateTime? l = dr["LastDt"] == DBNull.Value ? null : Convert.ToDateTime(dr["LastDt"]);
                resp.Rows.Add(new()
                {
                    dr["Label"]?.ToString() ?? "\u2014",
                    tot.ToString(),
                    $"{share:0.0}%",
                    IstDateHelper.FormatDisplayDate(f),
                    IstDateHelper.FormatDisplayDate(l)
                });
            }
        }

        private static void AddVerificationRow(SummaryReportResultResponse resp, string label, int count, int denom)
        {
            double share = Math.Round(count * 100.0 / denom, 1);
            resp.Rows.Add(new() { label, count.ToString(), $"{share:0.0}%" });
        }

        private static string TruncateCsv(string? csv, int maxItems)
        {
            if (string.IsNullOrWhiteSpace(csv)) return "\u2014";
            var parts = csv.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Where(s => s.Length > 0).Distinct().ToList();
            if (parts.Count <= maxItems) return string.Join(", ", parts);
            return string.Join(", ", parts.Take(maxItems)) + $" (+{parts.Count - maxItems} more)";
        }

        private static string BuildCatalogueCacheKey(ConsoleOfficerScope scope, SchemeCatalogueFilterRequest f)
        {
            var sb = new StringBuilder($"bc:cat:{scope.UserId}");
            if (f.FinancialYears != null) sb.Append($":fy={string.Join(",", f.FinancialYears.OrderBy(x => x))}");
            if (!string.IsNullOrWhiteSpace(f.FromDate)) sb.Append($":from={f.FromDate}");
            if (!string.IsNullOrWhiteSpace(f.ToDate)) sb.Append($":to={f.ToDate}");
            if (f.GenderIds != null) sb.Append($":g={string.Join(",", f.GenderIds.OrderBy(x => x))}");
            if (f.Districts != null) sb.Append($":d={string.Join(",", f.Districts.OrderBy(x => x))}");
            return sb.ToString();
        }

        private static string BuildSummaryCacheKey(SummaryReportRunRequest r, ConsoleOfficerScope scope)
        {
            string d = r.Districts == null ? "all" : string.Join(",", r.Districts.OrderBy(x => x));
            return $"bc:sum:{r.ReportKey}:{scope.UserId}:{r.FinancialYear}:{r.FromDate}:{r.ToDate}:{r.Membership}:{d}";
        }

        private static string BuildPeriodNote(SchemeCatalogueFilterRequest f)
        {
            string period = f.FinancialYears != null && f.FinancialYears.Count > 0
                ? $"in FY {string.Join(", ", f.FinancialYears.Select(IstDateHelper.FormatFinancialYearLabel))}"
                : (!string.IsNullOrWhiteSpace(f.FromDate) || !string.IsNullOrWhiteSpace(f.ToDate)
                    ? $"between {f.FromDate ?? "start"} and {f.ToDate ?? "today"}"
                    : "at any time");

            string dist = f.Districts == null || f.Districts.Count == 0
                ? "all scoped districts"
                : $"{f.Districts.Count} selected district(s)";

            return $"Applied, Fund released and Eligible count applications {period} in {dist}.";
        }

        private static string BuildSummaryBasis(SummaryReportRunRequest r)
        {
            string period = r.FinancialYear.HasValue
                ? $"FY {IstDateHelper.FormatFinancialYearLabel(r.FinancialYear.Value)}"
                : (!string.IsNullOrWhiteSpace(r.FromDate) || !string.IsNullOrWhiteSpace(r.ToDate)
                    ? $"{r.FromDate ?? "start"} to {r.ToDate ?? "today"}"
                    : "all dates");
            string dist = r.Districts == null || r.Districts.Count == 0
                ? "all scoped districts"
                : $"{r.Districts.Count} district(s)";
            return $"Covering {period} in {dist}.";
        }
    }
}
