using Model.BeneficiaryConsole;
using MySql.Data.MySqlClient;
using System.Data;
using System.Text;
using Utils;

namespace DAL
{
    /// <summary>
    /// Strictly read-only (SELECT-only) data access layer for the Beneficiary Console.
    /// Every query enforces server-side officer district/scheme scope and uses parameterized SQL.
    /// </summary>
    public class BeneficiaryConsoleDAL
    {
        private readonly string _connectionString;
        private readonly int _commandTimeoutSeconds;

        private static readonly Dictionary<string, string> DirectorySortWhitelist = new(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = "MemberName",
            ["appno"] = "sm.ApplicationNumber",
            ["tncwwb"] = "gd.Tncwwb",
            ["mobile"] = "gd.Mobile",
            ["aadhaar"] = "gd.AadharNumber",
            ["age"] = "gd.Age",
            ["gender"] = "genderVal.Value",
            ["caste"] = "casteVal.Value",
            ["district"] = "distVal.Value",
            ["scheme"] = "sm.SchemeName",
            ["status"] = "st.StatusName",
            ["created"] = "sm.CreatedDate",
            ["schemes"] = "SchemesCount"
        };

        private static readonly Dictionary<string, string> DetailedSchemeSortWhitelist = new(StringComparer.OrdinalIgnoreCase)
        {
            ["appno"] = "sm.ApplicationNumber",
            ["scheme"] = "sm.SchemeName",
            ["status"] = "st.StatusName",
            ["name"] = "MemberName",
            ["mobile"] = "gd.Mobile",
            ["aadhaar"] = "gd.AadharNumber",
            ["district"] = "distVal.Value",
            ["created"] = "sm.CreatedDate",
            ["cost"] = "SchemeCost"
        };

        public BeneficiaryConsoleDAL(string connectionString, int commandTimeoutSeconds = 60)
        {
            _connectionString = connectionString;
            _commandTimeoutSeconds = Math.Max(60, commandTimeoutSeconds);
        }

        private DataTable ExecuteQuery(string sql, List<MySqlParameter>? parameters = null)
        {
            var table = new DataTable();
            using var con = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(sql, con)
            {
                CommandType = CommandType.Text,
                CommandTimeout = _commandTimeoutSeconds
            };
            if (parameters != null && parameters.Count > 0)
                cmd.Parameters.AddRange(parameters.ToArray());

            con.Open();
            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }

        private object? ExecuteScalar(string sql, List<MySqlParameter>? parameters = null)
        {
            using var con = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(sql, con)
            {
                CommandType = CommandType.Text,
                CommandTimeout = _commandTimeoutSeconds
            };
            if (parameters != null && parameters.Count > 0)
                cmd.Parameters.AddRange(parameters.ToArray());

            con.Open();
            return cmd.ExecuteScalar();
        }

        public ConsoleOfficerScope GetOfficerScope(int userId)
        {
            var scope = new ConsoleOfficerScope { UserId = userId };
            if (userId <= 0) return scope;

            const string sql = @"
                SELECT Id, RoleId, DistrictsIds, SchemesIds, IsSuperAdmin, IFNULL(JobTitle, '') AS JobTitle
                FROM account_userdetails
                WHERE Id = @pUserId AND DeletedDate IS NULL
                LIMIT 1;";
            var dt = ExecuteQuery(sql, new List<MySqlParameter> { new("@pUserId", userId) });
            if (dt.Rows.Count == 0) return scope;

            var dr = dt.Rows[0];
            scope.RoleId = Convert.ToInt32(dr["RoleId"]);
            scope.IsSuperAdmin = Convert.ToBoolean(dr["IsSuperAdmin"]);
            scope.Designation = dr["JobTitle"]?.ToString() ?? string.Empty;
            scope.DistrictIds = ParseIntCsv(dr["DistrictsIds"]?.ToString());
            scope.SchemeIds = ParseIntCsv(dr["SchemesIds"]?.ToString());

            // Admin / SuperAdmin or user with no district assigned sees full registry (GEN-05)
            scope.IsUnrestrictedDistricts = scope.IsSuperAdmin || scope.DistrictIds.Count == 0;
            scope.IsUnrestrictedSchemes = scope.IsSuperAdmin || scope.SchemeIds.Count == 0;
            scope.IncludeUnassignedDistrictRecords = scope.IsSuperAdmin
                || scope.Designation.Contains("HQ", StringComparison.OrdinalIgnoreCase)
                || scope.Designation.Contains("ADM", StringComparison.OrdinalIgnoreCase)
                || scope.Designation.Contains("LCU", StringComparison.OrdinalIgnoreCase);

            return scope;
        }

        private static List<int> ParseIntCsv(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return new List<int>();
            return csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out int id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();
        }

        private static void AppendScopeFilter(StringBuilder where, List<MySqlParameter> prms, ConsoleOfficerScope scope, string distCol = "gd.DistrictId", string schemeCol = "sm.SchemeId")
        {
            if (scope.UserId <= 0)
            {
                where.Append(" AND 1 = 0 ");
                return;
            }

            if (!scope.IsUnrestrictedDistricts && scope.DistrictIds.Count > 0)
            {
                var pNames = new List<string>();
                for (int i = 0; i < scope.DistrictIds.Count; i++)
                {
                    string pn = $"@pScopeDist{i}";
                    pNames.Add(pn);
                    prms.Add(new MySqlParameter(pn, scope.DistrictIds[i]));
                }
                if (scope.IncludeUnassignedDistrictRecords)
                    where.Append($" AND ({distCol} IN ({string.Join(",", pNames)}) OR IFNULL({distCol}, 0) = 0) ");
                else
                    where.Append($" AND {distCol} IN ({string.Join(",", pNames)}) ");
            }

            if (!scope.IsUnrestrictedSchemes && scope.SchemeIds.Count > 0)
            {
                var pNames = new List<string>();
                for (int i = 0; i < scope.SchemeIds.Count; i++)
                {
                    string pn = $"@pScopeSch{i}";
                    pNames.Add(pn);
                    prms.Add(new MySqlParameter(pn, scope.SchemeIds[i]));
                }
                where.Append($" AND {schemeCol} IN ({string.Join(",", pNames)}) ");
            }
        }

        private static void AppendStatusFilter(StringBuilder where, string? statusFilter)
        {
            if (string.Equals(statusFilter, "active", StringComparison.OrdinalIgnoreCase))
                where.Append(" AND IFNULL(sm.StatusCode, 'SAVED') NOT IN ('SAVED', 'REJECTED') ");
            else if (string.Equals(statusFilter, "inactive", StringComparison.OrdinalIgnoreCase))
                where.Append(" AND IFNULL(sm.StatusCode, 'SAVED') IN ('SAVED', 'REJECTED') ");
        }

        private static void AppendDistrictListFilter(StringBuilder where, List<MySqlParameter> prms, List<string>? districts, string distCol = "gd.DistrictId", string prefix = "dF")
        {
            if (districts == null || districts.Count == 0) return;

            bool includeNone = districts.Any(d => string.Equals(d, "WITHOUT_DISTRICT", StringComparison.OrdinalIgnoreCase));
            var ids = districts
                .Select(d => int.TryParse(d, out int v) ? v : 0)
                .Where(v => v > 0)
                .Distinct()
                .ToList();

            var parts = new List<string>();
            if (ids.Count > 0)
            {
                var pNames = new List<string>();
                for (int i = 0; i < ids.Count; i++)
                {
                    string pn = $"@{prefix}{i}";
                    pNames.Add(pn);
                    prms.Add(new MySqlParameter(pn, ids[i]));
                }
                parts.Add($"{distCol} IN ({string.Join(",", pNames)})");
            }
            if (includeNone)
                parts.Add($"IFNULL({distCol}, 0) = 0");

            if (parts.Count > 0)
                where.Append($" AND ({string.Join(" OR ", parts)}) ");
        }

        private static void AppendIntListFilter(StringBuilder where, List<MySqlParameter> prms, List<int>? values, string col, string prefix)
        {
            if (values == null || values.Count == 0) return;
            var clean = values.Where(v => v > 0).Distinct().ToList();
            if (clean.Count == 0) return;

            var pNames = new List<string>();
            for (int i = 0; i < clean.Count; i++)
            {
                string pn = $"@{prefix}{i}";
                pNames.Add(pn);
                prms.Add(new MySqlParameter(pn, clean[i]));
            }
            where.Append($" AND {col} IN ({string.Join(",", pNames)}) ");
        }

        private static void AppendStringListFilter(StringBuilder where, List<MySqlParameter> prms, List<string>? values, string col, string prefix)
        {
            if (values == null || values.Count == 0) return;
            var clean = values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim()).Distinct().ToList();
            if (clean.Count == 0) return;

            var pNames = new List<string>();
            for (int i = 0; i < clean.Count; i++)
            {
                string pn = $"@{prefix}{i}";
                pNames.Add(pn);
                prms.Add(new MySqlParameter(pn, clean[i]));
            }
            where.Append($" AND {col} IN ({string.Join(",", pNames)}) ");
        }

        private static void AppendDateAndFyFilter(StringBuilder where, List<MySqlParameter> prms, List<int>? fys, string? fromDate, string? toDate, string dateCol, bool combineWithAnd)
        {
            bool hasFy = fys != null && fys.Count > 0;
            bool hasRange = !string.IsNullOrWhiteSpace(fromDate) || !string.IsNullOrWhiteSpace(toDate);

            if (hasFy)
            {
                var fyClauses = new List<string>();
                for (int i = 0; i < fys!.Count; i++)
                {
                    var (start, end) = IstDateHelper.GetFinancialYearRange(fys[i]);
                    string ps = $"@pFyS{i}";
                    string pe = $"@pFyE{i}";
                    prms.Add(new MySqlParameter(ps, start));
                    prms.Add(new MySqlParameter(pe, end));
                    fyClauses.Add($"({dateCol} >= {ps} AND {dateCol} <= {pe})");
                }
                where.Append($" AND ({string.Join(" OR ", fyClauses)}) ");
            }

            if (hasRange && (combineWithAnd || !hasFy))
            {
                if (IstDateHelper.TryParseInputDate(fromDate, out var fromDt, out _) && fromDt != default)
                {
                    prms.Add(new MySqlParameter("@pFromDt", fromDt.Date));
                    where.Append($" AND {dateCol} >= @pFromDt ");
                }
                if (IstDateHelper.TryParseInputDate(toDate, out var toDt, out _) && toDt != default)
                {
                    prms.Add(new MySqlParameter("@pToDt", toDt.Date.AddDays(1).AddTicks(-1)));
                    where.Append($" AND {dateCol} <= @pToDt ");
                }
            }
        }

        public DirectoryFilterOptionsDto GetFilterOptions(ConsoleOfficerScope scope)
        {
            var dto = new DirectoryFilterOptionsDto();

            // Districts scoped to officer
            var distSql = new StringBuilder(@"
                SELECT cv.Id, cv.Value
                FROM master_configuration_values cv
                INNER JOIN master_configuration_category cc ON cc.Id = cv.CategoryId
                WHERE IFNULL(cv.Deletedby, 0) = 0 AND cc.CategoryCode = 'DISTRICT' AND cc.IsGeneralCategory = 1 ");
            var distParams = new List<MySqlParameter>();
            if (!scope.IsUnrestrictedDistricts && scope.DistrictIds.Count > 0)
            {
                var pNames = new List<string>();
                for (int i = 0; i < scope.DistrictIds.Count; i++)
                {
                    string pn = $"@d{i}";
                    pNames.Add(pn);
                    distParams.Add(new MySqlParameter(pn, scope.DistrictIds[i]));
                }
                distSql.Append($" AND cv.Id IN ({string.Join(",", pNames)}) ");
            }
            distSql.Append(" ORDER BY cv.Value;");
            foreach (DataRow dr in ExecuteQuery(distSql.ToString(), distParams).Rows)
            {
                dto.Districts.Add(new LookupOptionDto
                {
                    Value = dr["Id"].ToString() ?? "",
                    Label = dr["Value"].ToString() ?? ""
                });
            }
            if (scope.IsUnrestrictedDistricts || scope.IncludeUnassignedDistrictRecords)
                dto.Districts.Add(new LookupOptionDto { Value = "WITHOUT_DISTRICT", Label = "Without district" });

            // Financial years derived from scheme_masterdetails
            const string fySql = @"
                SELECT DISTINCT
                    CASE WHEN MONTH(CreatedDate) >= 4 THEN YEAR(CreatedDate) ELSE YEAR(CreatedDate) - 1 END AS FyYear
                FROM scheme_masterdetails
                WHERE DeletedDate IS NULL AND CreatedDate IS NOT NULL
                ORDER BY FyYear DESC;";
            foreach (DataRow dr in ExecuteQuery(fySql).Rows)
            {
                if (int.TryParse(dr["FyYear"]?.ToString(), out int y) && y >= 1900)
                {
                    dto.FinancialYears.Add(new LookupOptionDto
                    {
                        Value = y.ToString(),
                        Label = IstDateHelper.FormatFinancialYearLabel(y),
                        Hint = $"1 Apr {y} to 31 Mar {y + 1}"
                    });
                }
            }

            // Application statuses
            const string statusSql = @"
                SELECT StatusCode, StatusName
                FROM config_statusmaster
                ORDER BY Id;";
            foreach (DataRow dr in ExecuteQuery(statusSql).Rows)
            {
                dto.ApplicationStatuses.Add(new LookupOptionDto
                {
                    Value = dr["StatusCode"].ToString() ?? "",
                    Label = dr["StatusName"].ToString() ?? ""
                });
            }

            // Status buckets
            const string bucketSql = @"
                SELECT DISTINCT BucketCode, BucketName
                FROM config_statusgroup
                ORDER BY SortOrder, BucketName;";
            foreach (DataRow dr in ExecuteQuery(bucketSql).Rows)
            {
                dto.StatusBuckets.Add(new LookupOptionDto
                {
                    Value = dr["BucketCode"].ToString() ?? "",
                    Label = dr["BucketName"].ToString() ?? ""
                });
            }

            // Schemes
            var schemeSql = new StringBuilder("SELECT Id, SchemeName FROM config_schememaster WHERE 1=1 ");
            var schParams = new List<MySqlParameter>();
            if (!scope.IsUnrestrictedSchemes && scope.SchemeIds.Count > 0)
                AppendIntListFilter(schemeSql, schParams, scope.SchemeIds, "Id", "sOpt");
            schemeSql.Append(" ORDER BY SchemeName;");
            foreach (DataRow dr in ExecuteQuery(schemeSql.ToString(), schParams).Rows)
            {
                dto.Schemes.Add(new LookupOptionDto
                {
                    Value = dr["Id"].ToString() ?? "",
                    Label = dr["SchemeName"].ToString() ?? ""
                });
            }

            // General lookups: Gender, Community, Caste
            dto.Genders = LoadConfigValuesByCode("GENDER");
            dto.Communities = LoadConfigValuesByCode("COMMUNITY");
            dto.Castes = LoadConfigValuesByCode("CASTE");

            return dto;
        }

        private List<LookupOptionDto> LoadConfigValuesByCode(string categoryCode)
        {
            const string sql = @"
                SELECT cv.Id, cv.Value
                FROM master_configuration_values cv
                INNER JOIN master_configuration_category cc ON cc.Id = cv.CategoryId
                WHERE IFNULL(cv.Deletedby, 0) = 0 AND cc.CategoryCode = @pCode AND cc.IsGeneralCategory = 1
                ORDER BY cv.Value;";
            var list = new List<LookupOptionDto>();
            foreach (DataRow dr in ExecuteQuery(sql, new List<MySqlParameter> { new("@pCode", categoryCode) }).Rows)
            {
                list.Add(new LookupOptionDto
                {
                    Value = dr["Id"].ToString() ?? "",
                    Label = dr["Value"].ToString() ?? ""
                });
            }
            return list;
        }

        public LocalBodyCascadeResponse GetLocalBodyCascade(ConsoleOfficerScope scope, List<string>? districts, string? area, List<int>? blockIds)
        {
            var resp = new LocalBodyCascadeResponse
            {
                Areas = new List<LookupOptionDto>
                {
                    new() { Value = "Rural", Label = "Rural" },
                    new() { Value = "Urban", Label = "Urban" }
                },
                UrbanTypes = new List<LookupOptionDto>
                {
                    new() { Value = "Corporation", Label = "Corporation" },
                    new() { Value = "Municipality", Label = "Municipality" },
                    new() { Value = "Town Panchayat", Label = "Town Panchayat" }
                }
            };

            var distIds = (districts ?? new List<string>())
                .Select(d => int.TryParse(d, out int id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (distIds.Count == 0 && !scope.IsUnrestrictedDistricts)
                distIds = scope.DistrictIds;

            if (string.Equals(area, "Rural", StringComparison.OrdinalIgnoreCase))
            {
                resp.Blocks = LoadDependentConfig("BLOCK", distIds);
                if (blockIds != null && blockIds.Count > 0)
                    resp.VillagePanchayats = LoadDependentConfig("VILLPANCHAYAT", blockIds);
            }
            else if (string.Equals(area, "Urban", StringComparison.OrdinalIgnoreCase))
            {
                var corps = LoadDependentConfigByName("Corporation", distIds, "Corporation");
                var munis = LoadDependentConfigByName("Municipality", distIds, "Municipality");
                var tps = LoadDependentConfigByName("Town Panchayat", distIds, "Town Panchayat");
                resp.UrbanBodies.AddRange(corps);
                resp.UrbanBodies.AddRange(munis);
                resp.UrbanBodies.AddRange(tps);
            }

            return resp;
        }

        private List<LookupOptionDto> LoadDependentConfig(string categoryCode, List<int> parentIds)
        {
            if (parentIds.Count == 0) return new List<LookupOptionDto>();
            var sql = new StringBuilder(@"
                SELECT DISTINCT mdv.Id, mdv.Value
                FROM master_configuration_dependent_values mdv
                INNER JOIN master_configuration_category cc ON cc.Id = mdv.CategoryId
                WHERE IFNULL(mdv.Deletedby, 0) = 0 AND cc.CategoryCode = @pCode ");
            var prms = new List<MySqlParameter> { new("@pCode", categoryCode) };
            AppendIntListFilter(sql, prms, parentIds, "mdv.ConfigurationId", "depP");
            sql.Append(" ORDER BY mdv.Value;");

            var list = new List<LookupOptionDto>();
            foreach (DataRow dr in ExecuteQuery(sql.ToString(), prms).Rows)
                list.Add(new LookupOptionDto { Value = dr["Id"].ToString() ?? "", Label = dr["Value"].ToString() ?? "" });
            return list;
        }

        private List<LookupOptionDto> LoadDependentConfigByName(string categoryName, List<int> parentIds, string hint)
        {
            if (parentIds.Count == 0) return new List<LookupOptionDto>();
            var sql = new StringBuilder(@"
                SELECT DISTINCT mdv.Id, mdv.Value
                FROM master_configuration_dependent_values mdv
                INNER JOIN master_configuration_category cc ON cc.Id = mdv.CategoryId
                WHERE IFNULL(mdv.Deletedby, 0) = 0 AND cc.Category = @pCat ");
            var prms = new List<MySqlParameter> { new("@pCat", categoryName) };
            AppendIntListFilter(sql, prms, parentIds, "mdv.ConfigurationId", $"depN{hint[0]}");
            sql.Append(" ORDER BY mdv.Value;");

            var list = new List<LookupOptionDto>();
            foreach (DataRow dr in ExecuteQuery(sql.ToString(), prms).Rows)
                list.Add(new LookupOptionDto { Value = dr["Id"].ToString() ?? "", Label = dr["Value"].ToString() ?? "", Hint = hint });
            return list;
        }

        public DirectoryPagedResponse SearchDirectory(DirectorySearchRequest req, ConsoleOfficerScope scope, PrivacyOptions privacy)
        {
            int pageSize = Math.Clamp(req.PageSize, 10, 500);
            int page = Math.Max(1, req.Page);
            int offset = (page - 1) * pageSize;

            var prms = new List<MySqlParameter>();
            var where = new StringBuilder(" WHERE sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);
            AppendStatusFilter(where, req.StatusFilter);
            AppendDistrictListFilter(where, prms, req.Districts);
            AppendStringListFilter(where, prms, req.ApplicationStatuses, "sm.StatusCode", "stF");
            AppendIntListFilter(where, prms, req.SchemeIds, "sm.SchemeId", "scF");
            AppendDateAndFyFilter(where, prms, req.FinancialYears, null, null, "sm.CreatedDate", false);

            string trimmedQ = (req.Query ?? string.Empty).Trim();
            if (string.Equals(trimmedQ, "Not provided", StringComparison.OrdinalIgnoreCase))
            {
                where.Append(" AND (IFNULL(TRIM(gd.Mobile), '') = '' OR IFNULL(TRIM(gd.AadharNumber), '') = '') ");
            }
            else if (!string.IsNullOrWhiteSpace(trimmedQ))
            {
                AppendSingleSearchFilter(where, prms, trimmedQ);
            }

            string countSql = $@"
                SELECT COUNT(*)
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                {where};";

            int total = Convert.ToInt32(ExecuteScalar(countSql, CloneParams(prms)) ?? 0);

            string sortSql = BuildOrderBy(req.SortColumn, req.SortDirection, req.StatusFilter);
            prms.Add(new MySqlParameter("@pLimit", pageSize));
            prms.Add(new MySqlParameter("@pOffset", offset));

            string dataSql = $@"
                SELECT
                    sm.Id AS LatestMasterId,
                    IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                    TRIM(CONCAT(IFNULL(gd.FirstName, ''), ' ', IFNULL(gd.LastName, ''))) AS MemberName,
                    IFNULL(NULLIF(sm.ApplicationNumber, ''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                    NULLIF(TRIM(gd.Tncwwb), '') AS TncwwbId,
                    gd.Mobile,
                    gd.AadharNumber,
                    gd.Age,
                    genderVal.Value AS GenderLabel,
                    casteVal.Value AS CasteLabel,
                    distVal.Value AS DistrictLabel,
                    sm.SchemeName,
                    IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Not submitted')) AS StatusName,
                    IFNULL(sg.BucketName, '') AS StatusBucket,
                    sm.CreatedDate,
                    CASE WHEN IFNULL(sm.StatusCode, 'SAVED') IN ('SAVED', 'REJECTED') THEN 0 ELSE 1 END AS IsActive,
                    1 AS SchemesCount
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN master_configuration_values genderVal ON genderVal.Id = gd.Gender
                LEFT JOIN master_configuration_values casteVal ON casteVal.Id = gd.Caste
                {where}
                {sortSql}
                LIMIT @pLimit OFFSET @pOffset;";

            var dt = ExecuteQuery(dataSql, prms);
            var items = new List<DirectoryMemberRowDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
            {
                items.Add(MapDirectoryRow(dr, privacy));
            }

            // Flag duplicates across live records for this page (DUP-01)
            if (items.Count > 0)
            {
                var dupIds = GetDuplicateMasterIds(items.Select(x => x.LatestMasterId).ToList());
                foreach (var item in items)
                    item.IsDuplicate = dupIds.Contains(item.LatestMasterId);
            }

            string statusWord = req.StatusFilter.ToLowerInvariant() switch
            {
                "active" => "active ",
                "inactive" => "inactive ",
                _ => string.Empty
            };

            string summary = string.IsNullOrWhiteSpace(trimmedQ)
                ? $"Showing {total:N0} {statusWord}records."
                : total > 100
                    ? $"More than 100 records match \u201c{trimmedQ}\u201d ({total:N0} total) \u2014 narrow the search for faster review."
                    : $"{total:N0} record(s) matched \u201c{trimmedQ}\u201d.";

            return new DirectoryPagedResponse
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                IsBroadMatch = !string.IsNullOrWhiteSpace(trimmedQ) && total > 100,
                SummaryText = summary
            };
        }

        private static void AppendSingleSearchFilter(StringBuilder where, List<MySqlParameter> prms, string q)
        {
            string digits = BeneficiaryPrivacyHelper.DigitsOnly(q);
            var words = q.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (digits.Length >= 4 && System.Text.RegularExpressions.Regex.IsMatch(q.Replace(" ", "").Replace("+", "").Replace("-", ""), @"^\d+$"))
            {
                string mobile10 = BeneficiaryPrivacyHelper.NormaliseMobile10(q);
                string searchDigits = !string.IsNullOrEmpty(mobile10) ? mobile10 : digits;
                prms.Add(new MySqlParameter("@pQDigits", $"%{searchDigits}%"));
                where.Append(@" AND (
                    REPLACE(REPLACE(IFNULL(gd.Mobile,''), ' ', ''), '-', '') LIKE @pQDigits
                    OR REPLACE(IFNULL(gd.AadharNumber,''), ' ', '') LIKE @pQDigits
                    OR IFNULL(gd.Pincode,'') LIKE @pQDigits
                    OR IFNULL(gd.Tncwwb,'') LIKE @pQDigits
                    OR IFNULL(sm.ApplicationNumber,'') LIKE @pQDigits
                ) ");
                return;
            }

            // Multi-word AND phrase search across name, father's name, app no, district, village, taluk, tncwwb
            for (int i = 0; i < words.Length; i++)
            {
                string pn = $"@pQw{i}";
                prms.Add(new MySqlParameter(pn, $"%{words[i]}%"));
                where.Append($@" AND (
                    CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,'')) LIKE {pn}
                    OR IFNULL(gd.FathersName,'') LIKE {pn}
                    OR IFNULL(sm.ApplicationNumber,'') LIKE {pn}
                    OR IFNULL(sm.TemporaryNumber,'') LIKE {pn}
                    OR IFNULL(gd.Tncwwb,'') LIKE {pn}
                    OR IFNULL(gd.Village,'') LIKE {pn}
                    OR IFNULL(gd.AadharNumber,'') LIKE {pn}
                    OR IFNULL(gd.Mobile,'') LIKE {pn}
                    OR EXISTS (SELECT 1 FROM master_configuration_values dcv WHERE dcv.Id = gd.DistrictId AND dcv.Value LIKE {pn})
                    OR EXISTS (SELECT 1 FROM master_configuration_values tcv WHERE tcv.Id = gd.TalukId AND tcv.Value LIKE {pn})
                ) ");
            }
        }

        private static string BuildOrderBy(string? sortColumn, string? sortDirection, string statusFilter)
        {
            string dir = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
            if (!string.IsNullOrWhiteSpace(sortColumn) && DirectorySortWhitelist.TryGetValue(sortColumn, out string? mapped))
            {
                return $" ORDER BY CASE WHEN {mapped} IS NULL OR TRIM({mapped}) = '' THEN 1 ELSE 0 END, {mapped} {dir}, sm.Id DESC ";
            }

            // Default ranking: active first under All, then newest created (MDS-11)
            string activePrefix = string.Equals(statusFilter, "all", StringComparison.OrdinalIgnoreCase)
                ? "CASE WHEN IFNULL(sm.StatusCode, 'SAVED') IN ('SAVED', 'REJECTED') THEN 1 ELSE 0 END ASC, "
                : string.Empty;
            return $" ORDER BY {activePrefix} sm.CreatedDate DESC, sm.Id DESC ";
        }

        private static DirectoryMemberRowDto MapDirectoryRow(DataRow dr, PrivacyOptions privacy)
        {
            DateTime? created = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
            string name = dr["MemberName"]?.ToString()?.Trim() ?? string.Empty;
            return new DirectoryMemberRowDto
            {
                LatestMasterId = Convert.ToInt32(dr["LatestMasterId"]),
                ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                MemberName = string.IsNullOrWhiteSpace(name) ? "\u2014" : name,
                ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                TncwwbId = dr["TncwwbId"] == DBNull.Value ? "\u2014" : (dr["TncwwbId"]?.ToString() ?? "\u2014"),
                Mobile = BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), privacy.MaskPhoneInReports, "\u2014"),
                Aadhaar = BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), privacy.MaskAadhaar, "\u2014"),
                Age = dr["Age"] == DBNull.Value ? null : Convert.ToInt32(dr["Age"]),
                Gender = dr["GenderLabel"] == DBNull.Value ? "\u2014" : (dr["GenderLabel"]?.ToString() ?? "\u2014"),
                Caste = dr["CasteLabel"] == DBNull.Value ? "\u2014" : (dr["CasteLabel"]?.ToString() ?? "\u2014"),
                District = dr["DistrictLabel"] == DBNull.Value ? "\u2014" : (dr["DistrictLabel"]?.ToString() ?? "\u2014"),
                LatestSchemeName = dr["SchemeName"]?.ToString() ?? "\u2014",
                ApplicationStatus = dr["StatusName"]?.ToString() ?? "Not submitted",
                StatusBucket = dr["StatusBucket"]?.ToString() ?? string.Empty,
                RecordCreated = created,
                RecordCreatedDisplay = IstDateHelper.FormatDisplayDate(created),
                SchemesCount = Convert.ToInt32(dr["SchemesCount"]),
                IsActive = Convert.ToInt32(dr["IsActive"]) == 1
            };
        }

        public MultiSearchResponse SearchMultiValues(SearchParseResult parsed, string statusFilter, ConsoleOfficerScope scope, PrivacyOptions privacy)
        {
            var response = new MultiSearchResponse
            {
                SearchedCount = parsed.Tokens.Count,
                TruncatedToMax = parsed.TruncatedToMax,
                TruncationMessage = parsed.TruncatedToMax
                    ? "Only the first 50 values were searched. Split the rest into another search."
                    : null
            };

            var seenMembers = new HashSet<int>();
            var seenSchemes = new HashSet<int>();

            foreach (var token in parsed.Tokens)
            {
                var term = new MultiSearchTermDto
                {
                    ValueSearched = token.Raw,
                    ReadAs = token.Kind.ToString(),
                    Normalised = token.Normalised,
                    SuggestedRewrite = token.SuggestedRewrite
                };

                if (token.Kind == SearchTokenKind.Text && token.Raw.Trim().Length < 2)
                {
                    term.ResultLabel = "Could not be searched";
                    term.Reason = "Too short to search for. Give at least two characters.";
                    term.NeedsAttention = true;
                    response.NotFoundCount++;
                    response.AttentionCount++;
                    response.Terms.Add(term);
                    continue;
                }

                if (token.Kind == SearchTokenKind.Number && token.Normalised.Length < 4)
                {
                    term.ResultLabel = "Could not be searched";
                    term.Reason = "Number of the wrong length (minimum 4 digits required).";
                    term.NeedsAttention = true;
                    response.NotFoundCount++;
                    response.AttentionCount++;
                    response.Terms.Add(term);
                    continue;
                }

                var req = new DirectorySearchRequest
                {
                    Query = token.Normalised,
                    StatusFilter = statusFilter,
                    Page = 1,
                    PageSize = 50
                };
                var matches = SearchDirectory(req, scope, privacy);
                term.MatchCount = matches.TotalCount;

                if (matches.TotalCount == 0)
                {
                    term.ResultLabel = "Not found";
                    term.Reason = DetermineNotFoundReason(token, scope);
                    term.NeedsAttention = true;
                    response.NotFoundCount++;
                    response.AttentionCount++;
                }
                else
                {
                    term.ResultLabel = matches.TotalCount == 1 ? "1 matched" : $"{matches.TotalCount} matched";
                    foreach (var m in matches.Items)
                    {
                        m.MatchedBy = token.Raw;
                        term.MatchedRecords.Add(m);
                        if (seenMembers.Add(m.LatestMasterId))
                            response.MemberMatches.Add(m);

                        if (seenSchemes.Add(m.LatestMasterId))
                        {
                            response.SchemeMatches.Add(new DetailedSchemeReportRowDto
                            {
                                ApplicantId = m.ApplicantId,
                                MasterId = m.LatestMasterId,
                                ApplicationNumber = m.ApplicationNumber,
                                SchemeName = m.LatestSchemeName,
                                SchemeStatus = m.ApplicationStatus,
                                MemberName = m.MemberName,
                                Mobile = m.Mobile,
                                Aadhaar = m.Aadhaar,
                                District = m.District,
                                CreatedDateDisplay = m.RecordCreatedDisplay,
                                MatchedBy = token.Raw
                            });
                        }
                    }

                    if (matches.TotalCount > 1)
                    {
                        term.NeedsAttention = true;
                        response.AttentionCount++;
                        term.SharedIdentifierNote = token.Kind switch
                        {
                            SearchTokenKind.Aadhaar => "Same person applied multiple times or an Aadhaar number entered on multiple applications.",
                            SearchTokenKind.Mobile => "A household often shares one mobile number, so multiple matches may be relatives.",
                            SearchTokenKind.ApplicationNo => "Duplicate application number in the registry.",
                            _ => null
                        };
                    }
                    response.MatchedTermCount++;
                }

                if (!string.IsNullOrEmpty(token.Warning))
                {
                    term.Reason = token.Warning;
                    term.NeedsAttention = true;
                }

                response.Terms.Add(term);
            }

            // Sort terms needing attention first (MDM-08)
            response.Terms = response.Terms
                .OrderByDescending(t => t.NeedsAttention)
                .ThenBy(t => t.MatchCount)
                .ToList();

            return response;
        }

        private string DetermineNotFoundReason(ParsedSearchToken token, ConsoleOfficerScope scope)
        {
            if (token.Kind == SearchTokenKind.Pincode) return "Pincode not found.";

            if (!scope.IsUnrestrictedDistricts && (token.Kind == SearchTokenKind.Aadhaar || token.Kind == SearchTokenKind.Mobile || token.Kind == SearchTokenKind.ApplicationNo))
            {
                // Check unscoped existence to report out-of-scope accurately (MDM-12)
                var unrestricted = new ConsoleOfficerScope { UserId = scope.UserId, IsSuperAdmin = true, IsUnrestrictedDistricts = true, IsUnrestrictedSchemes = true };
                var probe = SearchDirectory(new DirectorySearchRequest { Query = token.Normalised, StatusFilter = "all", PageSize = 1 }, unrestricted, new PrivacyOptions());
                if (probe.TotalCount > 0)
                    return $"No beneficiary in your assigned districts carries this {token.Kind.ToString().ToLowerInvariant()}.";
            }

            return token.Kind == SearchTokenKind.Text
                ? "Name or place not found in the registry."
                : "Identifier not in the registry.";
        }

        public HashSet<int> GetDuplicateMasterIds(List<int> masterIds)
        {
            var result = new HashSet<int>();
            if (masterIds.Count == 0) return result;

            var prms = new List<MySqlParameter>();
            var pNames = new List<string>();
            for (int i = 0; i < masterIds.Count; i++)
            {
                string pn = $"@m{i}";
                pNames.Add(pn);
                prms.Add(new MySqlParameter(pn, masterIds[i]));
            }

            string sql = $@"
                SELECT DISTINCT gd.MasterId
                FROM scheme_generaldetails gd
                INNER JOIN scheme_masterdetails sm ON sm.Id = gd.MasterId AND sm.DeletedDate IS NULL
                WHERE gd.MasterId IN ({string.Join(",", pNames)})
                  AND (
                    (IFNULL(TRIM(gd.Mobile), '') <> '' AND EXISTS (
                        SELECT 1 FROM scheme_generaldetails g2
                        INNER JOIN scheme_masterdetails s2 ON s2.Id = g2.MasterId AND s2.DeletedDate IS NULL
                        WHERE g2.MasterId <> gd.MasterId
                          AND RIGHT(REPLACE(REPLACE(TRIM(g2.Mobile), ' ', ''), '-', ''), 10) = RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile), ' ', ''), '-', ''), 10)
                          AND CHAR_LENGTH(RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile), ' ', ''), '-', ''), 10)) = 10
                    ))
                    OR
                    (IFNULL(TRIM(gd.AadharNumber), '') <> '' AND EXISTS (
                        SELECT 1 FROM scheme_generaldetails g3
                        INNER JOIN scheme_masterdetails s3 ON s3.Id = g3.MasterId AND s3.DeletedDate IS NULL
                        WHERE g3.MasterId <> gd.MasterId
                          AND REPLACE(TRIM(g3.AadharNumber), ' ', '') = REPLACE(TRIM(gd.AadharNumber), ' ', '')
                          AND CHAR_LENGTH(REPLACE(TRIM(gd.AadharNumber), ' ', '')) = 12
                    ))
                  );";

            foreach (DataRow dr in ExecuteQuery(sql, prms).Rows)
                result.Add(Convert.ToInt32(dr["MasterId"]));

            return result;
        }

        public DuplicatePanelResponse GetDuplicatePanel(int masterId, ConsoleOfficerScope scope, PrivacyOptions privacy)
        {
            const string headSql = @"
                SELECT sm.Id AS MasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       TRIM(CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,''))) AS MemberName,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       gd.Mobile, gd.AadharNumber
                FROM scheme_masterdetails sm
                INNER JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                WHERE sm.Id = @pId AND sm.DeletedDate IS NULL
                LIMIT 1;";
            var dt = ExecuteQuery(headSql, new List<MySqlParameter> { new("@pId", masterId) });
            if (dt.Rows.Count == 0) return new DuplicatePanelResponse();

            var head = dt.Rows[0];
            string rawMobile = head["Mobile"]?.ToString() ?? string.Empty;
            string rawAadhaar = head["AadharNumber"]?.ToString() ?? string.Empty;
            string normMobile = BeneficiaryPrivacyHelper.NormaliseMobile10(rawMobile);
            string normAadhaar = BeneficiaryPrivacyHelper.NormaliseAadhaar12(rawAadhaar);

            var resp = new DuplicatePanelResponse
            {
                ApplicantId = Convert.ToInt32(head["ApplicantId"]),
                MemberName = head["MemberName"]?.ToString() ?? "\u2014",
                ApplicationNumber = head["ApplicationNumber"]?.ToString() ?? "\u2014",
                MobileDisplay = BeneficiaryPrivacyHelper.MaskMobile(rawMobile, privacy.MaskPhoneInReports),
                AadhaarDisplay = BeneficiaryPrivacyHelper.MaskAadhaar(rawAadhaar, privacy.MaskAadhaar)
            };

            if (string.IsNullOrEmpty(normMobile) && string.IsNullOrEmpty(normAadhaar))
                return resp;

            var prms = new List<MySqlParameter> { new("@pSelfId", masterId) };
            var conds = new List<string>();
            string sameMobileExpr = "0";
            string sameAadhaarExpr = "0";

            if (!string.IsNullOrEmpty(normMobile))
            {
                prms.Add(new MySqlParameter("@pMob", normMobile));
                sameMobileExpr = "CASE WHEN RIGHT(REPLACE(REPLACE(IFNULL(gd.Mobile,''), ' ', ''), '-', ''), 10) = @pMob THEN 1 ELSE 0 END";
                conds.Add("RIGHT(REPLACE(REPLACE(IFNULL(gd.Mobile,''), ' ', ''), '-', ''), 10) = @pMob");
            }
            if (!string.IsNullOrEmpty(normAadhaar))
            {
                prms.Add(new MySqlParameter("@pAad", normAadhaar));
                sameAadhaarExpr = "CASE WHEN REPLACE(IFNULL(gd.AadharNumber,''), ' ', '') = @pAad THEN 1 ELSE 0 END";
                conds.Add("REPLACE(IFNULL(gd.AadharNumber,''), ' ', '') = @pAad");
            }

            string matchSql = $@"
                SELECT sm.Id AS MasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       TRIM(CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,''))) AS MemberName,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       IFNULL(distVal.Value, '\u2014') AS District,
                       IFNULL(gd.DistrictId, 0) AS DistrictId,
                       sm.CreatedDate,
                       IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved')) AS StatusName,
                       {sameMobileExpr} AS SameMobile,
                       {sameAadhaarExpr} AS SameAadhaar
                FROM scheme_masterdetails sm
                INNER JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                WHERE sm.DeletedDate IS NULL
                  AND sm.Id <> @pSelfId
                  AND ({string.Join(" OR ", conds)})
                ORDER BY (SameMobile + SameAadhaar) DESC, sm.CreatedDate DESC
                LIMIT 50;";

            var mdt = ExecuteQuery(matchSql, prms);
            foreach (DataRow dr in mdt.Rows)
            {
                bool sameMob = Convert.ToInt32(dr["SameMobile"]) == 1;
                bool sameAad = Convert.ToInt32(dr["SameAadhaar"]) == 1;
                if (sameMob) resp.MobileSharedCount++;
                if (sameAad) resp.AadhaarSharedCount++;

                int distId = Convert.ToInt32(dr["DistrictId"]);
                bool inScope = scope.IsUnrestrictedDistricts
                    || scope.DistrictIds.Contains(distId)
                    || (scope.IncludeUnassignedDistrictRecords && distId == 0);

                DateTime? dtReg = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
                resp.Matches.Add(new DuplicateMatchDto
                {
                    MasterId = Convert.ToInt32(dr["MasterId"]),
                    ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                    MemberName = dr["MemberName"]?.ToString() ?? "\u2014",
                    ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                    District = dr["District"]?.ToString() ?? "\u2014",
                    RegisteredDateDisplay = IstDateHelper.FormatDisplayDate(dtReg),
                    Status = dr["StatusName"]?.ToString() ?? "",
                    SameMobile = sameMob,
                    SameAadhaar = sameAad,
                    InOfficerScope = inScope
                });
            }
            resp.TotalMatches = resp.Matches.Count;
            return resp;
        }

        public BeneficiaryProfileRaw? GetProfileRaw(int masterId, ConsoleOfficerScope scope)
        {
            var prms = new List<MySqlParameter> { new("@pMasterId", masterId) };
            var where = new StringBuilder(" WHERE sm.Id = @pMasterId AND sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);

            string sql = $@"
                SELECT sm.Id AS MasterId, sm.SchemeId, sm.SchemeCode, sm.SchemeName,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       sm.StatusCode, IFNULL(st.StatusName, sm.StatusCode) AS StatusName,
                       IFNULL(sg.BucketName, '') AS StatusBucket,
                       sm.CreatedBy AS ApplicantId, sm.CreatedDate, sm.SubmittedDate,
                       sm.ApplicantImage, sm.ApplicantImageFileType,
                       gd.FirstName, gd.LastName, gd.FathersName, gd.DateofBirth, gd.Age,
                       gd.Gender, genderVal.Value AS GenderLabel,
                       gd.Religion, relVal.Value AS ReligionLabel,
                       gd.Caste, casteVal.Value AS CasteLabel,
                       subCasteVal.Value AS SubCasteLabel,
                       gd.AadharNumber, gd.Mobile, gd.AlternateMobile, gd.EmalId,
                       gd.FamilyCardNumber, gd.VoterId, gd.Tncwwb,
                       gd.Occupation, gd.AnnualIncome, gd.IsSanitaryworker,
                       gd.DistrictId, distVal.Value AS DistrictLabel,
                       talukVal.Value AS TalukLabel, gd.Village, gd.Street1, gd.Street2, gd.Pincode,
                       gd.LocalBody, blockVal.Value AS BlockLabel, vpVal.Value AS VpLabel,
                       corpVal.Value AS CorpLabel, muniVal.Value AS MuniLabel, tpVal.Value AS TpLabel
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN master_configuration_values genderVal ON genderVal.Id = gd.Gender
                LEFT JOIN master_configuration_values relVal ON relVal.Id = gd.Religion
                LEFT JOIN master_configuration_values casteVal ON casteVal.Id = gd.Caste
                LEFT JOIN master_configuration_dependent_values subCasteVal ON subCasteVal.Id = gd.SubCaste
                LEFT JOIN master_configuration_dependent_values talukVal ON talukVal.Id = gd.TalukId
                LEFT JOIN master_configuration_dependent_values blockVal ON blockVal.Id = gd.BlockId
                LEFT JOIN master_configuration_dependent_values vpVal ON vpVal.Id = gd.VillagePanchayatId
                LEFT JOIN master_configuration_dependent_values corpVal ON corpVal.Id = gd.CorporationId
                LEFT JOIN master_configuration_dependent_values muniVal ON muniVal.Id = gd.MunicipalityId
                LEFT JOIN master_configuration_dependent_values tpVal ON tpVal.Id = gd.TownPanchayatId
                {where}
                LIMIT 1;";

            var dt = ExecuteQuery(sql, prms);
            if (dt.Rows.Count == 0) return null;

            var dr = dt.Rows[0];
            int applicantId = dr["ApplicantId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ApplicantId"]);
            string normAadhaar = BeneficiaryPrivacyHelper.NormaliseAadhaar12(dr["AadharNumber"]?.ToString());
            string normMobile = BeneficiaryPrivacyHelper.NormaliseMobile10(dr["Mobile"]?.ToString());
            string firstName = (dr["FirstName"]?.ToString() ?? string.Empty).Trim();

            // Fetch applications belonging strictly to this beneficiary (avoid pulling unrelated records from shared operator/test CreatedBy IDs)
            var appSql = new StringBuilder(@"
                SELECT sm.Id AS MasterId, sm.SchemeId, IFNULL(cs.SchemeName, sm.SchemeName) AS SchemeName,
                       IFNULL(cs.SchemeName_Ta, '') AS SchemeNameTa,
                       IFNULL(MAX(sgm.GroupName), 'Other') AS GroupName,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       CASE WHEN IFNULL(sm.StatusCode,'SAVED') = 'SAVED' THEN 1 ELSE 0 END AS IsDraft,
                       sm.StatusCode, IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved')) AS StatusName,
                       IFNULL(sgrp.BucketName, '') AS StatusBucket,
                       sm.SubmittedDate, sm.CreatedDate,
                       MAX(COALESCE(NULLIF(edp.SubsidyAmount, 0), NULLIF(edp.Finance_Total, 0), NULLIF(edp.ProjectOrQuotationAmount, 0), NULLIF(ins.FinalSubsidyAmount, 0))) AS SchemeCost
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_schememaster cs ON cs.Id = sm.SchemeId
                LEFT JOIN config_scheme_detail_master csd ON csd.SchemeCode = cs.SchemeCode AND csd.DeletedDate IS NULL
                LEFT JOIN config_scheme_group_master sgm ON sgm.GroupCode = csd.GroupCode AND sgm.DeletedDate IS NULL
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN config_statusgroup sgrp ON sgrp.StatusCode = sm.StatusCode
                LEFT JOIN scheme_edp_costdetails edp ON edp.MasterId = sm.Id
                LEFT JOIN scheme_interest_subsidy ins ON ins.MasterId = sm.Id
                WHERE sm.DeletedDate IS NULL ");
            var appPrms = new List<MySqlParameter> { new("@pMId", masterId) };
            if (!string.IsNullOrEmpty(normAadhaar) && !string.IsNullOrEmpty(firstName))
            {
                appSql.Append(" AND (sm.Id = @pMId OR (REPLACE(IFNULL(gd.AadharNumber,''), ' ', '') = @pAad AND LOWER(TRIM(IFNULL(gd.FirstName,''))) = LOWER(@pFirst))) ");
                appPrms.Add(new MySqlParameter("@pAad", normAadhaar));
                appPrms.Add(new MySqlParameter("@pFirst", firstName));
            }
            else if (applicantId > 0 && !string.IsNullOrEmpty(normMobile) && !string.IsNullOrEmpty(firstName))
            {
                appSql.Append(" AND (sm.Id = @pMId OR (sm.CreatedBy = @pAppId AND RIGHT(REPLACE(REPLACE(IFNULL(gd.Mobile,''),' ',''),'-',''), 10) = @pMob AND LOWER(TRIM(IFNULL(gd.FirstName,''))) = LOWER(@pFirst))) ");
                appPrms.Add(new MySqlParameter("@pAppId", applicantId));
                appPrms.Add(new MySqlParameter("@pMob", normMobile));
                appPrms.Add(new MySqlParameter("@pFirst", firstName));
            }
            else
            {
                appSql.Append(" AND sm.Id = @pMId ");
            }
            appSql.Append(" GROUP BY sm.Id ORDER BY sm.CreatedDate DESC LIMIT 100;");

            var appsDt = ExecuteQuery(appSql.ToString(), appPrms);

            // Bank details from scheme_edp_costdetails / scheme_interest_subsidy
            const string bankSql = @"
                SELECT edp.AccountNumber, edp.IFSC, bnk.Value AS BankName, brn.Value AS BranchName
                FROM scheme_edp_costdetails edp
                LEFT JOIN master_configuration_values bnk ON bnk.Id = edp.BankId
                LEFT JOIN master_configuration_dependent_values brn ON brn.Id = edp.BranchId
                WHERE edp.MasterId = @pMasterId AND (IFNULL(edp.AccountNumber,'') <> '' OR IFNULL(edp.IFSC,'') <> '')
                UNION ALL
                SELECT ins.BankAccountNumber AS AccountNumber, ins.BankIFSC AS IFSC, ins.Bank AS BankName, ins.BankBranch AS BranchName
                FROM scheme_interest_subsidy ins
                WHERE ins.MasterId = @pMasterId AND (IFNULL(ins.BankAccountNumber,'') <> '' OR IFNULL(ins.BankIFSC,'') <> '');";
            var bankDt = ExecuteQuery(bankSql, new List<MySqlParameter> { new("@pMasterId", masterId) });

            // Documents across this application
            const string docSql = @"
                SELECT Id, MasterId, DocumentName, OriginalFileName, SavedFileName, FileType, IFNULL(IsRequired, 0) AS IsRequired
                FROM scheme_document_details
                WHERE MasterId = @pMasterId
                ORDER BY Id;";
            var docDt = ExecuteQuery(docSql, new List<MySqlParameter> { new("@pMasterId", masterId) });

            // Approval history across related applications
            var masterIds = appsDt.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["MasterId"])).Distinct().ToList();
            if (!masterIds.Contains(masterId)) masterIds.Add(masterId);

            var histDt = new DataTable();
            if (masterIds.Count > 0)
            {
                var hPrms = new List<MySqlParameter>();
                var hNames = new List<string>();
                for (int i = 0; i < masterIds.Count; i++)
                {
                    string pn = $"@hm{i}";
                    hNames.Add(pn);
                    hPrms.Add(new MySqlParameter(pn, masterIds[i]));
                }
                string histSql = $@"
                    SELECT mac.MasterId, mac.StatusCodeFrom, mac.StatusCodeTo, mac.Status, mac.ApprovalComment,
                           mac.Reason, mac.CreatedDate, IFNULL(mac.IsBulkApproval, 0) AS IsBulkApproval,
                           TRIM(CONCAT(IFNULL(au.FirstName,''), ' ', IFNULL(au.LastName,''))) AS ByUser
                    FROM master_approval_comments mac
                    LEFT JOIN account_userdetails au ON au.Id = mac.CreatedBy
                    WHERE mac.MasterId IN ({string.Join(",", hNames)})
                    ORDER BY mac.CreatedDate ASC, mac.Id ASC;";
                histDt = ExecuteQuery(histSql, hPrms);
            }

            return new BeneficiaryProfileRaw
            {
                HeadRow = dr,
                ApplicationsTable = appsDt,
                BankTable = bankDt,
                DocumentsTable = docDt,
                ApprovalHistoryTable = histDt
            };
        }

        public List<SchemeRuleRow> GetSchemeCatalogueRules(SchemeOverridesOptions overrides)
        {
            const string sql = @"
                SELECT cs.Id AS SchemeId, cs.SchemeCode, cs.SchemeName, IFNULL(cs.SchemeName_Ta, '') AS SchemeNameTa,
                       IFNULL(sgm.GroupCode, 'OTHER') AS GroupCode,
                       IFNULL(sgm.GroupName, 'Other') AS GroupName,
                       IFNULL(sgm.GroupNameTamil, '') AS GroupNameTa,
                       csd.AmountAvail, csd.Subsidy,
                       msc.Id AS RuleId, msc.DeletedDate AS RuleDeletedDate,
                       msc.MinimumAge, msc.MaximumAge, msc.FinancialYearFrom, msc.FinancialYearTo,
                       msc.Casteids, msc.Relgionids, msc.Genderids, msc.Districtids,
                       msc.IsAlreadyAvailed, msc.IsSanitaryWorkerScheme, msc.SubsidyPerScheme,
                       (SELECT COUNT(*) FROM config_scheme_subsidy_configuration ssc WHERE ssc.SchemeId = cs.Id) AS CommunityCostCount
                FROM config_schememaster cs
                LEFT JOIN config_scheme_detail_master csd ON csd.SchemeCode = cs.SchemeCode AND csd.DeletedDate IS NULL
                LEFT JOIN config_scheme_group_master sgm ON sgm.GroupCode = csd.GroupCode AND sgm.DeletedDate IS NULL
                LEFT JOIN master_schemeconfiguration msc ON msc.SchemeId = cs.Id
                ORDER BY sgm.GroupName, cs.SchemeName;";

            var list = new List<SchemeRuleRow>();
            var seenSchemeIds = new HashSet<int>();
            var dt = ExecuteQuery(sql);

            foreach (DataRow dr in dt.Rows)
            {
                int schemeId = Convert.ToInt32(dr["SchemeId"]);
                string code = dr["SchemeCode"]?.ToString() ?? string.Empty;

                if (overrides.Exclude.Any(x => string.Equals(x, code, StringComparison.OrdinalIgnoreCase) || x == schemeId.ToString()))
                    continue;
                if (!seenSchemeIds.Add(schemeId)) continue;

                bool hasRule = dr["RuleId"] != DBNull.Value;
                bool ruleActive = hasRule && dr["RuleDeletedDate"] == DBNull.Value;

                list.Add(new SchemeRuleRow
                {
                    SchemeId = schemeId,
                    SchemeCode = code,
                    SchemeName = dr["SchemeName"]?.ToString() ?? $"Scheme {schemeId}",
                    SchemeNameTa = dr["SchemeNameTa"]?.ToString() ?? string.Empty,
                    GroupCode = dr["GroupCode"]?.ToString() ?? "OTHER",
                    GroupName = dr["GroupName"]?.ToString() ?? "Other",
                    GroupNameTa = dr["GroupNameTa"]?.ToString() ?? string.Empty,
                    AmountAvail = dr["AmountAvail"]?.ToString() ?? string.Empty,
                    HasRule = hasRule,
                    RuleActive = ruleActive,
                    MinimumAge = dr["MinimumAge"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MinimumAge"]),
                    MaximumAge = dr["MaximumAge"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MaximumAge"]),
                    FinancialYearFrom = dr["FinancialYearFrom"] == DBNull.Value ? null : Convert.ToDateTime(dr["FinancialYearFrom"]),
                    FinancialYearTo = dr["FinancialYearTo"] == DBNull.Value ? null : Convert.ToDateTime(dr["FinancialYearTo"]),
                    CasteIds = ParseIntCsv(dr["Casteids"]?.ToString()),
                    ReligionIds = ParseIntCsv(dr["Relgionids"]?.ToString()),
                    GenderIds = ParseIntCsv(dr["Genderids"]?.ToString()),
                    DistrictIds = ParseIntCsv(dr["Districtids"]?.ToString()),
                    IsSanitaryOnly = string.Equals(dr["IsSanitaryWorkerScheme"]?.ToString(), "YES", StringComparison.OrdinalIgnoreCase)
                                     || string.Equals(dr["IsSanitaryWorkerScheme"]?.ToString(), "1", StringComparison.OrdinalIgnoreCase),
                    CannotAvailTwice = string.Equals(dr["IsAlreadyAvailed"]?.ToString(), "NO", StringComparison.OrdinalIgnoreCase),
                    SubsidyPerScheme = dr["SubsidyPerScheme"] == DBNull.Value ? null : Convert.ToDecimal(dr["SubsidyPerScheme"]),
                    HasCommunityCost = Convert.ToInt32(dr["CommunityCostCount"]) > 0
                });
            }
            return list;
        }

        public Dictionary<int, SchemeAggregateStats> GetSchemeCatalogueAggregates(ConsoleOfficerScope scope, SchemeCatalogueFilterRequest filter)
        {
            var prms = new List<MySqlParameter>();
            var where = new StringBuilder(" WHERE sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);
            AppendDistrictListFilter(where, prms, filter.Districts);
            AppendIntListFilter(where, prms, filter.GenderIds, "gd.Gender", "gCat");
            AppendDateAndFyFilter(where, prms, filter.FinancialYears, filter.FromDate, filter.ToDate, "sm.CreatedDate", false);

            string sql = $@"
                SELECT sm.SchemeId,
                       COUNT(*) AS AppliedCount,
                       SUM(CASE WHEN IFNULL(sg.BucketCode, '') IN ('APPROVED', 'COMPLETED') OR IFNULL(sm.StatusCode,'') IN ('APPROVED','SANCTIONED','SUBSIDYRELEASED','LOANDISBURSED') THEN 1 ELSE 0 END) AS ApprovedCount,
                       SUM(CASE WHEN IFNULL(sg.BucketCode, '') = 'COMPLETED' OR IFNULL(sm.StatusCode,'') IN ('SUBSIDYRELEASED','LOANDISBURSED') THEN 1 ELSE 0 END) AS ReleasedCount,
                       SUM(CASE WHEN IFNULL(sg.BucketCode, '') = 'COMPLETED' OR IFNULL(sm.StatusCode,'') IN ('SUBSIDYRELEASED','LOANDISBURSED') THEN IFNULL(COALESCE(NULLIF(edp.SubsidyAmount,0), NULLIF(edp.Finance_Total,0), ins.FinalSubsidyAmount), 0) ELSE 0 END) AS ReleasedAmount,
                       SUM(CASE WHEN IFNULL(sm.StatusCode,'SAVED') <> 'SAVED' AND IFNULL(sg.BucketCode,'') NOT IN ('COMPLETED','REJECTED') AND IFNULL(sm.StatusCode,'') NOT IN ('SUBSIDYRELEASED','LOANDISBURSED','REJECTED') THEN 1 ELSE 0 END) AS PendingCount,
                       SUM(CASE WHEN IFNULL(sm.StatusCode,'SAVED') <> 'SAVED' AND IFNULL(sg.BucketCode,'') NOT IN ('COMPLETED','REJECTED') AND IFNULL(sm.StatusCode,'') NOT IN ('SUBSIDYRELEASED','LOANDISBURSED','REJECTED') THEN IFNULL(COALESCE(NULLIF(edp.SubsidyAmount,0), NULLIF(edp.Finance_Total,0), ins.FinalSubsidyAmount), 0) ELSE 0 END) AS PendingAmount,
                       SUM(CASE WHEN IFNULL(sm.StatusCode,'SAVED') <> 'SAVED' AND IFNULL(sg.BucketCode,'') NOT IN ('COMPLETED','REJECTED') AND IFNULL(sm.StatusCode,'') NOT IN ('SUBSIDYRELEASED','LOANDISBURSED','REJECTED') AND COALESCE(NULLIF(edp.SubsidyAmount,0), NULLIF(edp.Finance_Total,0), ins.FinalSubsidyAmount) IS NULL THEN 1 ELSE 0 END) AS PendingNoAmountCount
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                LEFT JOIN scheme_edp_costdetails edp ON edp.MasterId = sm.Id
                LEFT JOIN scheme_interest_subsidy ins ON ins.MasterId = sm.Id
                {where}
                GROUP BY sm.SchemeId;";

            var map = new Dictionary<int, SchemeAggregateStats>();
            foreach (DataRow dr in ExecuteQuery(sql, prms).Rows)
            {
                int id = Convert.ToInt32(dr["SchemeId"]);
                map[id] = new SchemeAggregateStats
                {
                    AppliedCount = Convert.ToInt32(dr["AppliedCount"]),
                    ApprovedCount = Convert.ToInt32(dr["ApprovedCount"]),
                    FundReleasedCount = Convert.ToInt32(dr["ReleasedCount"]),
                    FundReleasedAmount = Convert.ToDecimal(dr["ReleasedAmount"]),
                    PaymentPendingCount = Convert.ToInt32(dr["PendingCount"]),
                    FundToBeReleasedAmount = Convert.ToDecimal(dr["PendingAmount"]),
                    PendingNoAmountCount = Convert.ToInt32(dr["PendingNoAmountCount"])
                };
            }
            return map;
        }

        public List<ApplicantProfileSnapshot> GetApplicantSnapshotsForEligibility(ConsoleOfficerScope scope, SchemeCatalogueFilterRequest filter)
        {
            var prms = new List<MySqlParameter>();
            var where = new StringBuilder(" WHERE sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);
            AppendDistrictListFilter(where, prms, filter.Districts);
            AppendIntListFilter(where, prms, filter.GenderIds, "gd.Gender", "gEl");
            AppendDateAndFyFilter(where, prms, filter.FinancialYears, filter.FromDate, filter.ToDate, "sm.CreatedDate", false);

            // Take latest application snapshot per distinct applicant/Aadhaar
            string sql = $@"
                SELECT sm.Id AS MasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       gd.Age, gd.Gender, gd.Caste, gd.Religion, gd.DistrictId,
                       IFNULL(gd.IsSanitaryworker, 0) AS IsSanitaryWorker,
                       GROUP_CONCAT(DISTINCT sm.SchemeId) AS AppliedSchemeIds
                FROM scheme_masterdetails sm
                INNER JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                {where}
                GROUP BY COALESCE(NULLIF(sm.CreatedBy, 0), sm.Id);";

            var list = new List<ApplicantProfileSnapshot>();
            foreach (DataRow dr in ExecuteQuery(sql, prms).Rows)
            {
                list.Add(new ApplicantProfileSnapshot
                {
                    MasterId = Convert.ToInt32(dr["MasterId"]),
                    ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                    Age = dr["Age"] == DBNull.Value ? null : Convert.ToInt32(dr["Age"]),
                    GenderId = dr["Gender"] == DBNull.Value ? null : Convert.ToInt32(dr["Gender"]),
                    CasteId = dr["Caste"] == DBNull.Value ? null : Convert.ToInt32(dr["Caste"]),
                    ReligionId = dr["Religion"] == DBNull.Value ? null : Convert.ToInt32(dr["Religion"]),
                    DistrictId = dr["DistrictId"] == DBNull.Value ? null : Convert.ToInt32(dr["DistrictId"]),
                    IsSanitaryWorker = Convert.ToInt32(dr["IsSanitaryWorker"]) == 1,
                    AppliedSchemeIds = ParseIntCsv(dr["AppliedSchemeIds"]?.ToString()).ToHashSet()
                });
            }
            return list;
        }

        public CommunitySubsidyMatrixDto GetCommunitySubsidyMatrix(int schemeId)
        {
            const string sql = @"
                SELECT ssc.CommunityId, IFNULL(cv.Value, CONCAT('Community #', ssc.CommunityId)) AS CommunityName,
                       ssc.SubsidyCost, ssc.SubsidyPercentage
                FROM config_scheme_subsidy_configuration ssc
                LEFT JOIN master_configuration_values cv ON cv.Id = ssc.CommunityId
                WHERE ssc.SchemeId = @pSchemeId
                ORDER BY cv.Value;";

            var dt = ExecuteQuery(sql, new List<MySqlParameter> { new("@pSchemeId", schemeId) });
            var matrix = new CommunitySubsidyMatrixDto { SchemeId = schemeId, HasData = dt.Rows.Count > 0 };
            if (!matrix.HasData) return matrix;

            var cells = new List<CommunitySubsidyCellDto>();
            foreach (DataRow dr in dt.Rows)
            {
                decimal? cost = dr["SubsidyCost"] == DBNull.Value ? null : Convert.ToDecimal(dr["SubsidyCost"]);
                decimal? pct = dr["SubsidyPercentage"] == DBNull.Value ? null : Convert.ToDecimal(dr["SubsidyPercentage"]);
                string comm = dr["CommunityName"]?.ToString() ?? string.Empty;
                string disp = cost.HasValue && cost > 0
                    ? $"₹{cost.Value:N0}" + (pct.HasValue && pct > 0 ? $" ({pct.Value:0.#}%)" : "")
                    : (pct.HasValue && pct > 0 ? $"{pct.Value:0.#}%" : "\u2014");

                matrix.Communities.Add(comm);
                cells.Add(new CommunitySubsidyCellDto
                {
                    CommunityName = comm,
                    SubsidyCost = cost,
                    SubsidyPercentage = pct,
                    DisplayValue = disp
                });
            }

            string? modeDisplay = cells.GroupBy(c => c.DisplayValue).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key;
            matrix.UsualRateLabel = string.IsNullOrEmpty(modeDisplay) ? "" : $"Usually {modeDisplay}";
            foreach (var c in cells)
                c.DiffersFromUsual = !string.IsNullOrEmpty(modeDisplay) && c.DisplayValue != modeDisplay && c.DisplayValue != "\u2014";

            matrix.Cells = cells;
            return matrix;
        }

        public SchemeDrillDownResponse GetSchemeDrillDownApplied(SchemeDrillDownRequest req, ConsoleOfficerScope scope, PrivacyOptions privacy)
        {
            int pageSize = Math.Clamp(req.PageSize, 10, 500);
            int page = Math.Max(1, req.Page);
            int offset = (page - 1) * pageSize;

            var prms = new List<MySqlParameter> { new("@pSchemeId", req.SchemeId) };
            var where = new StringBuilder(" WHERE sm.DeletedDate IS NULL AND sm.SchemeId = @pSchemeId ");
            AppendScopeFilter(where, prms, scope);
            AppendDistrictListFilter(where, prms, req.Districts);
            AppendIntListFilter(where, prms, req.GenderIds, "gd.Gender", "sdGen");
            AppendIntListFilter(where, prms, req.CommunityIds, "gd.Caste", "sdCast");
            AppendDateAndFyFilter(where, prms, req.FinancialYears, req.FromDate, req.ToDate, "sm.CreatedDate", false);

            if (req.StageBuckets != null && req.StageBuckets.Count > 0 && !req.StageBuckets.Contains("ALL"))
                AppendStringListFilter(where, prms, req.StageBuckets, "IFNULL(sg.BucketCode, sm.StatusCode)", "sdStg");

            if (!string.IsNullOrWhiteSpace(req.Query))
                AppendSingleSearchFilter(where, prms, req.Query.Trim());

            string countSql = $@"
                SELECT COUNT(*)
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                {where};";
            int total = Convert.ToInt32(ExecuteScalar(countSql, CloneParams(prms)) ?? 0);

            string order = string.Equals(req.SortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
            string orderCol = (req.SortColumn ?? "created").ToLowerInvariant() switch
            {
                "name" => "MemberName",
                "appno" => "sm.ApplicationNumber",
                "age" => "gd.Age",
                "district" => "distVal.Value",
                "status" => "st.StatusName",
                _ => "sm.CreatedDate"
            };

            prms.Add(new MySqlParameter("@pLim", pageSize));
            prms.Add(new MySqlParameter("@pOff", offset));

            string dataSql = $@"
                SELECT sm.Id AS MasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       TRIM(CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,''))) AS MemberName,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       gd.Age, IFNULL(distVal.Value, '\u2014') AS District,
                       gd.Mobile, gd.AadharNumber,
                       IFNULL(genderVal.Value, '\u2014') AS GenderLabel,
                       IFNULL(casteVal.Value, '\u2014') AS CasteLabel,
                       COALESCE(NULLIF(edp.SubsidyAmount,0), NULLIF(edp.Finance_Total,0), ins.FinalSubsidyAmount) AS Cost,
                       sm.SubmittedDate, sm.CreatedDate,
                       IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved')) AS StatusName,
                       IFNULL(sg.BucketName, '') AS StageBucket
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN config_statusgroup sg ON sg.StatusCode = sm.StatusCode
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN master_configuration_values genderVal ON genderVal.Id = gd.Gender
                LEFT JOIN master_configuration_values casteVal ON casteVal.Id = gd.Caste
                LEFT JOIN scheme_edp_costdetails edp ON edp.MasterId = sm.Id
                LEFT JOIN scheme_interest_subsidy ins ON ins.MasterId = sm.Id
                {where}
                ORDER BY {orderCol} {order}, sm.Id DESC
                LIMIT @pLim OFFSET @pOff;";

            var rows = new List<SchemeDrillDownRowDto>();
            foreach (DataRow dr in ExecuteQuery(dataSql, prms).Rows)
            {
                decimal? cost = dr["Cost"] == DBNull.Value ? null : Convert.ToDecimal(dr["Cost"]);
                DateTime? sub = dr["SubmittedDate"] == DBNull.Value
                    ? (dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]))
                    : Convert.ToDateTime(dr["SubmittedDate"]);

                rows.Add(new SchemeDrillDownRowDto
                {
                    MasterId = Convert.ToInt32(dr["MasterId"]),
                    ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                    MemberName = dr["MemberName"]?.ToString() ?? "\u2014",
                    ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                    Age = dr["Age"] == DBNull.Value ? null : Convert.ToInt32(dr["Age"]),
                    District = dr["District"]?.ToString() ?? "\u2014",
                    Mobile = BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), privacy.MaskPhoneInReports, "\u2014"),
                    Aadhaar = BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), privacy.MaskAadhaar, "\u2014"),
                    Gender = dr["GenderLabel"]?.ToString() ?? "\u2014",
                    Caste = dr["CasteLabel"]?.ToString() ?? "\u2014",
                    Cost = cost,
                    CostDisplay = cost.HasValue ? $"₹{cost.Value:N0}" : "\u2014",
                    SubmittedDisplay = IstDateHelper.FormatDisplayDate(sub),
                    Status = dr["StatusName"]?.ToString() ?? "\u2014",
                    StageBucket = dr["StageBucket"]?.ToString() ?? "\u2014"
                });
            }

            return new SchemeDrillDownResponse
            {
                SchemeId = req.SchemeId,
                TotalCount = total,
                AppliedTotal = total,
                Page = page,
                PageSize = pageSize,
                Items = rows
            };
        }

        public List<SchemeDrillDownRowDto> GetSchemeDrillDownCandidates(List<int> masterIds, PrivacyOptions privacy)
        {
            if (masterIds.Count == 0) return new List<SchemeDrillDownRowDto>();
            var prms = new List<MySqlParameter>();
            var pNames = new List<string>();
            for (int i = 0; i < masterIds.Count; i++)
            {
                string pn = $"@cId{i}";
                pNames.Add(pn);
                prms.Add(new MySqlParameter(pn, masterIds[i]));
            }

            string sql = $@"
                SELECT sm.Id AS MasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       TRIM(CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,''))) AS MemberName,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       gd.Age, IFNULL(distVal.Value, '\u2014') AS District,
                       gd.Mobile, gd.AadharNumber,
                       IFNULL(genderVal.Value, '\u2014') AS GenderLabel,
                       IFNULL(casteVal.Value, '\u2014') AS CasteLabel,
                       sm.CreatedDate,
                       IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved')) AS StatusName
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN master_configuration_values genderVal ON genderVal.Id = gd.Gender
                LEFT JOIN master_configuration_values casteVal ON casteVal.Id = gd.Caste
                WHERE sm.Id IN ({string.Join(",", pNames)})
                ORDER BY sm.CreatedDate DESC;";

            var list = new List<SchemeDrillDownRowDto>();
            foreach (DataRow dr in ExecuteQuery(sql, prms).Rows)
            {
                list.Add(new SchemeDrillDownRowDto
                {
                    MasterId = Convert.ToInt32(dr["MasterId"]),
                    ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                    MemberName = dr["MemberName"]?.ToString() ?? "\u2014",
                    ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                    Age = dr["Age"] == DBNull.Value ? null : Convert.ToInt32(dr["Age"]),
                    District = dr["District"]?.ToString() ?? "\u2014",
                    Mobile = BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), privacy.MaskPhoneInReports, "\u2014"),
                    Aadhaar = BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), privacy.MaskAadhaar, "\u2014"),
                    Gender = dr["GenderLabel"]?.ToString() ?? "\u2014",
                    Caste = dr["CasteLabel"]?.ToString() ?? "\u2014",
                    Status = dr["StatusName"]?.ToString() ?? "\u2014"
                });
            }
            return list;
        }

        public DataTable ExecuteSummaryQuery(string sql, List<MySqlParameter> prms)
            => ExecuteQuery(sql, prms);

        public string BuildSummaryPopulationWhere(SummaryReportRunRequest req, ConsoleOfficerScope scope, List<MySqlParameter> prms, bool ignoreMembership = false)
        {
            var where = new StringBuilder(" WHERE sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);
            if (!ignoreMembership)
                AppendStatusFilter(where, req.Membership);
            AppendDistrictListFilter(where, prms, req.Districts);
            AppendDateAndFyFilter(where, prms, req.FinancialYear.HasValue ? new List<int> { req.FinancialYear.Value } : null, req.FromDate, req.ToDate, "sm.CreatedDate", false);
            return where.ToString();
        }

        public DetailedReportPagedResponse<DetailedMemberReportRowDto> GetDetailedMemberReport(DetailedReportRequest req, ConsoleOfficerScope scope, PrivacyOptions privacy, bool forExport)
        {
            int pageSize = forExport ? 50000 : Math.Clamp(req.PageSize, 10, 1000);
            int page = Math.Max(1, req.Page);
            int offset = (page - 1) * pageSize;

            var prms = new List<MySqlParameter>();
            var where = BuildDetailedWhere(req, scope, prms, isSchemeReport: false);

            int total = 0;
            if (!forExport)
            {
                string countSql = $"SELECT COUNT(*) FROM scheme_masterdetails sm LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id {where};";
                total = Convert.ToInt32(ExecuteScalar(countSql, CloneParams(prms)) ?? 0);
            }

            string dir = string.Equals(req.SortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
            string orderCol = (req.SortColumn ?? "created").ToLowerInvariant() switch
            {
                "appno" => "sm.ApplicationNumber",
                "name" => "MemberName",
                "district" => "distVal.Value",
                "status" => "st.StatusName",
                "caste" => "casteVal.Value",
                _ => "sm.CreatedDate"
            };

            string limitSql = forExport ? string.Empty : " LIMIT @pLim OFFSET @pOff ";
            if (!forExport)
            {
                prms.Add(new MySqlParameter("@pLim", pageSize));
                prms.Add(new MySqlParameter("@pOff", offset));
            }

            string dataSql = $@"
                SELECT sm.Id AS LatestMasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       TRIM(CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,''))) AS MemberName,
                       gd.Mobile, gd.AadharNumber,
                       IFNULL(distVal.Value, '\u2014') AS District,
                       IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved')) AS ApplicationStatus,
                       IFNULL(casteVal.Value, '\u2014') AS Caste,
                       IFNULL(gd.LocalBody, '\u2014') AS LocalBodyArea,
                       COALESCE(vpVal.Value, muniVal.Value, tpVal.Value, corpVal.Value, blockVal.Value, '\u2014') AS LocalBodyName,
                       sm.CreatedDate
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN master_configuration_values casteVal ON casteVal.Id = gd.Caste
                LEFT JOIN master_configuration_dependent_values vpVal ON vpVal.Id = gd.VillagePanchayatId
                LEFT JOIN master_configuration_dependent_values blockVal ON blockVal.Id = gd.BlockId
                LEFT JOIN master_configuration_dependent_values corpVal ON corpVal.Id = gd.CorporationId
                LEFT JOIN master_configuration_dependent_values muniVal ON muniVal.Id = gd.MunicipalityId
                LEFT JOIN master_configuration_dependent_values tpVal ON tpVal.Id = gd.TownPanchayatId
                {where}
                ORDER BY {orderCol} {dir}, sm.Id DESC
                {limitSql};";

            var dt = ExecuteQuery(dataSql, prms);
            var rows = new List<DetailedMemberReportRowDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
            {
                DateTime? created = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
                rows.Add(new DetailedMemberReportRowDto
                {
                    LatestMasterId = Convert.ToInt32(dr["LatestMasterId"]),
                    ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                    ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                    MemberName = dr["MemberName"]?.ToString() ?? "\u2014",
                    Mobile = BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), privacy.MaskPhoneInReports, "\u2014"),
                    Aadhaar = BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), privacy.MaskAadhaar, "\u2014"),
                    District = dr["District"]?.ToString() ?? "\u2014",
                    SchemesApplied = 1,
                    ApplicationStatus = dr["ApplicationStatus"]?.ToString() ?? "\u2014",
                    Caste = dr["Caste"]?.ToString() ?? "\u2014",
                    LocalBodyArea = dr["LocalBodyArea"]?.ToString() ?? "\u2014",
                    LocalBodyName = dr["LocalBodyName"]?.ToString() ?? "\u2014",
                    CreatedDate = created,
                    CreatedDateDisplay = IstDateHelper.FormatDisplayDate(created)
                });
            }

            if (!forExport && rows.Count > 0)
            {
                var dupIds = GetDuplicateMasterIds(rows.Select(r => r.LatestMasterId).ToList());
                foreach (var r in rows) r.IsDuplicate = dupIds.Contains(r.LatestMasterId);
            }

            return new DetailedReportPagedResponse<DetailedMemberReportRowDto>
            {
                Items = rows,
                TotalCount = forExport ? rows.Count : total,
                Page = page,
                PageSize = pageSize,
                LocalBodyHeading = string.IsNullOrWhiteSpace(req.UrbanBodyType) ? "Name of Local Body" : $"{req.UrbanBodyType} Name"
            };
        }

        public DetailedReportPagedResponse<DetailedSchemeReportRowDto> GetDetailedSchemeReport(DetailedReportRequest req, ConsoleOfficerScope scope, PrivacyOptions privacy, bool forExport)
        {
            int pageSize = forExport ? 50000 : Math.Clamp(req.PageSize, 10, 1000);
            int page = Math.Max(1, req.Page);
            int offset = (page - 1) * pageSize;

            var prms = new List<MySqlParameter>();
            var where = BuildDetailedWhere(req, scope, prms, isSchemeReport: true);

            int total = 0;
            if (!forExport)
            {
                string countSql = $"SELECT COUNT(*) FROM scheme_masterdetails sm LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id {where};";
                total = Convert.ToInt32(ExecuteScalar(countSql, CloneParams(prms)) ?? 0);
            }

            string dir = string.Equals(req.SortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
            string orderCol = !string.IsNullOrWhiteSpace(req.SortColumn) && DetailedSchemeSortWhitelist.TryGetValue(req.SortColumn, out string? mapped)
                ? mapped
                : "sm.CreatedDate";

            string limitSql = forExport ? string.Empty : " LIMIT @pLim OFFSET @pOff ";
            if (!forExport)
            {
                prms.Add(new MySqlParameter("@pLim", pageSize));
                prms.Add(new MySqlParameter("@pOff", offset));
            }

            string dataSql = $@"
                SELECT sm.Id AS MasterId, IFNULL(sm.CreatedBy, 0) AS ApplicantId,
                       IFNULL(NULLIF(sm.ApplicationNumber,''), IFNULL(sm.TemporaryNumber, '\u2014')) AS ApplicationNumber,
                       sm.SchemeName,
                       IFNULL(st.StatusName, IFNULL(sm.StatusCode, 'Saved')) AS SchemeStatus,
                       TRIM(CONCAT(IFNULL(gd.FirstName,''), ' ', IFNULL(gd.LastName,''))) AS MemberName,
                       gd.Mobile, gd.AadharNumber,
                       IFNULL(distVal.Value, '\u2014') AS District,
                       sm.CreatedDate,
                       COALESCE(NULLIF(edp.SubsidyAmount,0), NULLIF(edp.Finance_Total,0), NULLIF(edp.ProjectOrQuotationAmount,0), ins.FinalSubsidyAmount) AS SchemeCost
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                LEFT JOIN config_statusmaster st ON st.StatusCode = sm.StatusCode
                LEFT JOIN master_configuration_values distVal ON distVal.Id = gd.DistrictId
                LEFT JOIN scheme_edp_costdetails edp ON edp.MasterId = sm.Id
                LEFT JOIN scheme_interest_subsidy ins ON ins.MasterId = sm.Id
                {where}
                ORDER BY {orderCol} {dir}, sm.Id DESC
                {limitSql};";

            var dt = ExecuteQuery(dataSql, prms);
            var rows = new List<DetailedSchemeReportRowDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
            {
                DateTime? created = dr["CreatedDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["CreatedDate"]);
                decimal? cost = dr["SchemeCost"] == DBNull.Value ? null : Convert.ToDecimal(dr["SchemeCost"]);
                rows.Add(new DetailedSchemeReportRowDto
                {
                    MasterId = Convert.ToInt32(dr["MasterId"]),
                    ApplicantId = Convert.ToInt32(dr["ApplicantId"]),
                    ApplicationNumber = dr["ApplicationNumber"]?.ToString() ?? "\u2014",
                    SchemeName = dr["SchemeName"]?.ToString() ?? "\u2014",
                    SchemeStatus = dr["SchemeStatus"]?.ToString() ?? "\u2014",
                    MemberName = dr["MemberName"]?.ToString() ?? "\u2014",
                    Mobile = BeneficiaryPrivacyHelper.MaskMobile(dr["Mobile"]?.ToString(), privacy.MaskPhoneInReports, "\u2014"),
                    Aadhaar = BeneficiaryPrivacyHelper.MaskAadhaar(dr["AadharNumber"]?.ToString(), privacy.MaskAadhaar, "\u2014"),
                    District = dr["District"]?.ToString() ?? "\u2014",
                    CreatedDate = created,
                    CreatedDateDisplay = IstDateHelper.FormatDisplayDate(created),
                    SchemeCost = cost,
                    SchemeCostDisplay = cost.HasValue ? $"₹{cost.Value:N0}" : "Not available"
                });
            }

            return new DetailedReportPagedResponse<DetailedSchemeReportRowDto>
            {
                Items = rows,
                TotalCount = forExport ? rows.Count : total,
                Page = page,
                PageSize = pageSize
            };
        }

        private static StringBuilder BuildDetailedWhere(DetailedReportRequest req, ConsoleOfficerScope scope, List<MySqlParameter> prms, bool isSchemeReport)
        {
            var where = new StringBuilder(" WHERE sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);
            AppendDistrictListFilter(where, prms, req.Districts);
            AppendIntListFilter(where, prms, req.SchemeIds, "sm.SchemeId", "drSch");
            AppendStringListFilter(where, prms, req.ApplicationStatuses, "sm.StatusCode", "drSt");
            AppendIntListFilter(where, prms, req.GenderIds, "gd.Gender", "drGen");
            AppendIntListFilter(where, prms, req.CasteIds, "gd.Caste", "drCas");
            // CRM-03: Financial year and date range are combined (AND)
            AppendDateAndFyFilter(where, prms, req.FinancialYears, req.FromDate, req.ToDate, "sm.CreatedDate", combineWithAnd: true);

            if (!string.IsNullOrWhiteSpace(req.Query))
                AppendSingleSearchFilter(where, prms, req.Query.Trim());

            if (!string.IsNullOrWhiteSpace(req.LocalBodyArea))
            {
                prms.Add(new MySqlParameter("@pLbArea", req.LocalBodyArea));
                where.Append(" AND gd.LocalBody = @pLbArea ");
            }
            if (!isSchemeReport)
            {
                AppendIntListFilter(where, prms, req.BlockIds, "gd.BlockId", "drBlk");
                AppendIntListFilter(where, prms, req.VillagePanchayatIds, "gd.VillagePanchayatId", "drVp");
                if (req.UrbanBodyIds != null && req.UrbanBodyIds.Count > 0)
                {
                    var pNames = new List<string>();
                    for (int i = 0; i < req.UrbanBodyIds.Count; i++)
                    {
                        string pn = $"@drUrb{i}";
                        pNames.Add(pn);
                        prms.Add(new MySqlParameter(pn, req.UrbanBodyIds[i]));
                    }
                    string joined = string.Join(",", pNames);
                    where.Append($" AND (gd.CorporationId IN ({joined}) OR gd.MunicipalityId IN ({joined}) OR gd.TownPanchayatId IN ({joined})) ");
                }

                switch ((req.MissingFilter ?? "any").ToLowerInvariant())
                {
                    case "no_mobile":
                        where.Append(" AND IFNULL(TRIM(gd.Mobile),'') = '' ");
                        break;
                    case "no_aadhaar":
                        where.Append(" AND IFNULL(TRIM(gd.AadharNumber),'') = '' ");
                        break;
                    case "no_district":
                        where.Append(" AND IFNULL(gd.DistrictId, 0) = 0 ");
                        break;
                    case "no_gender":
                        where.Append(" AND IFNULL(gd.Gender, 0) = 0 ");
                        break;
                    case "no_local_body":
                        where.Append(" AND IFNULL(TRIM(gd.LocalBody),'') = '' ");
                        break;
                    case "missing_any":
                        where.Append(" AND (IFNULL(TRIM(gd.Mobile),'') = '' OR IFNULL(TRIM(gd.AadharNumber),'') = '' OR IFNULL(gd.DistrictId,0) = 0 OR IFNULL(gd.Gender,0) = 0) ");
                        break;
                }

                if (string.Equals(req.DuplicateFilter, "duplicates", StringComparison.OrdinalIgnoreCase))
                {
                    where.Append(@" AND (
                        (IFNULL(TRIM(gd.Mobile),'') <> '' AND EXISTS (SELECT 1 FROM scheme_generaldetails g2 INNER JOIN scheme_masterdetails s2 ON s2.Id = g2.MasterId AND s2.DeletedDate IS NULL WHERE g2.MasterId <> gd.MasterId AND RIGHT(REPLACE(REPLACE(TRIM(g2.Mobile),' ',''),'-',''),10) = RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile),' ',''),'-',''),10)))
                        OR
                        (IFNULL(TRIM(gd.AadharNumber),'') <> '' AND EXISTS (SELECT 1 FROM scheme_generaldetails g3 INNER JOIN scheme_masterdetails s3 ON s3.Id = g3.MasterId AND s3.DeletedDate IS NULL WHERE g3.MasterId <> gd.MasterId AND REPLACE(TRIM(g3.AadharNumber),' ','') = REPLACE(TRIM(gd.AadharNumber),' ','')))
                    ) ");
                }
                else if (string.Equals(req.DuplicateFilter, "non_duplicates", StringComparison.OrdinalIgnoreCase))
                {
                    where.Append(@" AND NOT (
                        (IFNULL(TRIM(gd.Mobile),'') <> '' AND EXISTS (SELECT 1 FROM scheme_generaldetails g2 INNER JOIN scheme_masterdetails s2 ON s2.Id = g2.MasterId AND s2.DeletedDate IS NULL WHERE g2.MasterId <> gd.MasterId AND RIGHT(REPLACE(REPLACE(TRIM(g2.Mobile),' ',''),'-',''),10) = RIGHT(REPLACE(REPLACE(TRIM(gd.Mobile),' ',''),'-',''),10)))
                        OR
                        (IFNULL(TRIM(gd.AadharNumber),'') <> '' AND EXISTS (SELECT 1 FROM scheme_generaldetails g3 INNER JOIN scheme_masterdetails s3 ON s3.Id = g3.MasterId AND s3.DeletedDate IS NULL WHERE g3.MasterId <> gd.MasterId AND REPLACE(TRIM(g3.AadharNumber),' ','') = REPLACE(TRIM(gd.AadharNumber),' ','')))
                    ) ");
                }
            }

            return where;
        }

        public (string SavedFileName, string FileExtension, string OriginalFileName)? GetAuthorizedDocument(int masterId, int docId, ConsoleOfficerScope scope)
        {
            var prms = new List<MySqlParameter>
            {
                new("@pMasterId", masterId),
                new("@pDocId", docId)
            };
            var where = new StringBuilder(" WHERE d.MasterId = @pMasterId AND d.Id = @pDocId AND sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);

            string sql = $@"
                SELECT d.SavedFileName, d.FileType, d.OriginalFileName
                FROM scheme_document_details d
                INNER JOIN scheme_masterdetails sm ON sm.Id = d.MasterId
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                {where}
                LIMIT 1;";

            var dt = ExecuteQuery(sql, prms);
            if (dt.Rows.Count == 0) return null;

            var dr = dt.Rows[0];
            string saved = dr["SavedFileName"]?.ToString() ?? string.Empty;
            string ext = dr["FileType"]?.ToString() ?? string.Empty;
            string orig = dr["OriginalFileName"]?.ToString() ?? "document";
            return string.IsNullOrWhiteSpace(saved) ? null : (saved, ext, orig);
        }

        public (string SavedFileName, string FileExtension)? GetAuthorizedApplicantPhoto(int masterId, ConsoleOfficerScope scope)
        {
            var prms = new List<MySqlParameter> { new("@pMasterId", masterId) };
            var where = new StringBuilder(" WHERE sm.Id = @pMasterId AND sm.DeletedDate IS NULL ");
            AppendScopeFilter(where, prms, scope);

            string sql = $@"
                SELECT sm.ApplicantImage, sm.ApplicantImageFileType
                FROM scheme_masterdetails sm
                LEFT JOIN scheme_generaldetails gd ON gd.MasterId = sm.Id
                {where}
                LIMIT 1;";

            var dt = ExecuteQuery(sql, prms);
            if (dt.Rows.Count == 0) return null;

            string img = dt.Rows[0]["ApplicantImage"]?.ToString() ?? string.Empty;
            string ext = dt.Rows[0]["ApplicantImageFileType"]?.ToString() ?? ".jpg";
            return string.IsNullOrWhiteSpace(img) ? null : (img, ext);
        }

        private static List<MySqlParameter> CloneParams(List<MySqlParameter> source)
            => source.Select(p => new MySqlParameter(p.ParameterName, p.Value)).ToList();
    }

    public sealed class BeneficiaryProfileRaw
    {
        public DataRow HeadRow { get; set; } = null!;
        public DataTable ApplicationsTable { get; set; } = new();
        public DataTable BankTable { get; set; } = new();
        public DataTable DocumentsTable { get; set; } = new();
        public DataTable ApprovalHistoryTable { get; set; } = new();
    }

    public sealed class SchemeRuleRow
    {
        public int SchemeId { get; set; }
        public string SchemeCode { get; set; } = string.Empty;
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeNameTa { get; set; } = string.Empty;
        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string GroupNameTa { get; set; } = string.Empty;
        public string AmountAvail { get; set; } = string.Empty;
        public bool HasRule { get; set; }
        public bool RuleActive { get; set; }
        public int MinimumAge { get; set; }
        public int MaximumAge { get; set; }
        public DateTime? FinancialYearFrom { get; set; }
        public DateTime? FinancialYearTo { get; set; }
        public List<int> CasteIds { get; set; } = new();
        public List<int> ReligionIds { get; set; } = new();
        public List<int> GenderIds { get; set; } = new();
        public List<int> DistrictIds { get; set; } = new();
        public bool IsSanitaryOnly { get; set; }
        public bool CannotAvailTwice { get; set; }
        public decimal? SubsidyPerScheme { get; set; }
        public bool HasCommunityCost { get; set; }
    }

    public sealed class SchemeAggregateStats
    {
        public int AppliedCount { get; set; }
        public int ApprovedCount { get; set; }
        public int FundReleasedCount { get; set; }
        public decimal FundReleasedAmount { get; set; }
        public int PaymentPendingCount { get; set; }
        public decimal FundToBeReleasedAmount { get; set; }
        public int PendingNoAmountCount { get; set; }
    }

    public sealed class ApplicantProfileSnapshot
    {
        public int MasterId { get; set; }
        public int ApplicantId { get; set; }
        public int? Age { get; set; }
        public int? GenderId { get; set; }
        public int? CasteId { get; set; }
        public int? ReligionId { get; set; }
        public int? DistrictId { get; set; }
        public bool IsSanitaryWorker { get; set; }
        public HashSet<int> AppliedSchemeIds { get; set; } = new();
    }
}
