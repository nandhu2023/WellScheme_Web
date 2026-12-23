using Model.BeneficiaryConsole;
using MySql.Data.MySqlClient;
using System.Data;
using System.Text.Json;
using Utils;

namespace DAL
{
    public class ReportScheduleDAL
    {
        private readonly string _connectionString;
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReportScheduleDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void EnsureSchema()
        {
            const string ddl = @"
                CREATE TABLE IF NOT EXISTS `bc_report_schedules` (
                  `Id` INT NOT NULL AUTO_INCREMENT,
                  `Name` VARCHAR(200) NOT NULL,
                  `IsEnabled` TINYINT(1) NOT NULL DEFAULT 1,
                  `ReportKind` VARCHAR(30) NOT NULL DEFAULT 'member_detail',
                  `SummaryReportKey` VARCHAR(60) NULL,
                  `AttachmentFormat` VARCHAR(20) NOT NULL DEFAULT 'Excel',
                  `FilterJson` LONGTEXT NULL,
                  `DateWindowMode` VARCHAR(30) NOT NULL DEFAULT 'all',
                  `Frequency` VARCHAR(30) NOT NULL DEFAULT 'Daily',
                  `RunTimeIst` VARCHAR(10) NOT NULL DEFAULT '08:00',
                  `DayOfWeek` INT NULL,
                  `DayOfMonth` INT NULL,
                  `IntervalMinutes` INT NULL,
                  `RecipientMode` VARCHAR(30) NOT NULL DEFAULT 'ByRole',
                  `RoleIdsCsv` VARCHAR(500) NULL,
                  `UserIdsCsv` VARCHAR(1000) NULL,
                  `AdditionalEmailsCsv` TEXT NULL,
                  `RespectOfficerScope` TINYINT(1) NOT NULL DEFAULT 1,
                  `SkipIfEmpty` TINYINT(1) NOT NULL DEFAULT 0,
                  `NextRunUtc` DATETIME NOT NULL,
                  `LastRunUtc` DATETIME NULL,
                  `LastStatus` VARCHAR(30) NOT NULL DEFAULT 'Pending',
                  `LastMessage` VARCHAR(500) NULL,
                  `CreatedBy` INT NOT NULL DEFAULT 0,
                  `CreatedDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                  `UpdatedBy` INT NULL,
                  `UpdatedDate` DATETIME NULL,
                  `DeletedDate` DATETIME NULL,
                  PRIMARY KEY (`Id`),
                  INDEX `idx_bc_sched_due` (`IsEnabled`, `DeletedDate`, `NextRunUtc`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

                CREATE TABLE IF NOT EXISTS `bc_report_schedule_logs` (
                  `Id` INT NOT NULL AUTO_INCREMENT,
                  `ScheduleId` INT NOT NULL,
                  `RunBatchId` VARCHAR(40) NOT NULL,
                  `OfficerUserId` INT NULL,
                  `RecipientEmail` VARCHAR(255) NOT NULL,
                  `AttachmentFormat` VARCHAR(20) NOT NULL DEFAULT 'Excel',
                  `AttachmentFileName` VARCHAR(255) NULL,
                  `RowCount` INT NOT NULL DEFAULT 0,
                  `Status` VARCHAR(30) NOT NULL,
                  `ErrorMessage` TEXT NULL,
                  `ExecutedUtc` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                  PRIMARY KEY (`Id`),
                  INDEX `idx_bc_sched_logs_sched` (`ScheduleId`, `ExecutedUtc`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;";

            using var con = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(ddl, con) { CommandType = CommandType.Text, CommandTimeout = 60 };
            con.Open();
            cmd.ExecuteNonQuery();
        }

        private DataTable ExecuteQuery(string sql, List<MySqlParameter>? parameters = null)
        {
            var dt = new DataTable();
            using var con = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(sql, con) { CommandType = CommandType.Text, CommandTimeout = 60 };
            if (parameters != null && parameters.Count > 0)
                cmd.Parameters.AddRange(parameters.ToArray());
            con.Open();
            using var da = new MySqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        private int ExecuteNonQuery(string sql, List<MySqlParameter>? parameters = null)
        {
            using var con = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(sql, con) { CommandType = CommandType.Text, CommandTimeout = 60 };
            if (parameters != null && parameters.Count > 0)
                cmd.Parameters.AddRange(parameters.ToArray());
            con.Open();
            return cmd.ExecuteNonQuery();
        }

        public List<ReportScheduleDto> GetSchedules()
        {
            const string sql = @"
                SELECT *
                FROM bc_report_schedules
                WHERE DeletedDate IS NULL
                ORDER BY IsEnabled DESC, Id DESC;";
            var dt = ExecuteQuery(sql);
            var list = new List<ReportScheduleDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
                list.Add(MapSchedule(dr));
            return list;
        }

        public ReportScheduleDto? GetScheduleById(int id)
        {
            const string sql = @"
                SELECT *
                FROM bc_report_schedules
                WHERE Id = @pId AND DeletedDate IS NULL
                LIMIT 1;";
            var dt = ExecuteQuery(sql, new List<MySqlParameter> { new("@pId", id) });
            return dt.Rows.Count == 0 ? null : MapSchedule(dt.Rows[0]);
        }

        public int SaveSchedule(ReportScheduleSaveRequest req, int userId, DateTime nextRunUtc)
        {
            string filterJson = JsonSerializer.Serialize(req.Filters ?? new ReportScheduleFilterConfig(), JsonOpts);
            string roleCsv = string.Join(",", (req.RoleIds ?? new List<int>()).Where(x => x > 0).Distinct());
            string userCsv = string.Join(",", (req.UserIds ?? new List<int>()).Where(x => x > 0).Distinct());
            string addEmails = (req.AdditionalEmailsCsv ?? string.Empty).Trim();

            var parameters = new List<MySqlParameter>
            {
                new("@pId", req.Id),
                new("@pName", req.Name.Trim()),
                new("@pEnabled", req.IsEnabled ? 1 : 0),
                new("@pKind", req.ReportKind),
                new("@pSumKey", (object?)req.SummaryReportKey ?? DBNull.Value),
                new("@pFormat", req.AttachmentFormat),
                new("@pFilterJson", filterJson),
                new("@pDateWindow", req.DateWindowMode),
                new("@pFreq", req.Frequency),
                new("@pTimeIst", req.RunTimeIst),
                new("@pDow", req.DayOfWeek.HasValue ? req.DayOfWeek.Value : DBNull.Value),
                new("@pDom", req.DayOfMonth.HasValue ? req.DayOfMonth.Value : DBNull.Value),
                new("@pIntMin", req.IntervalMinutes.HasValue ? req.IntervalMinutes.Value : DBNull.Value),
                new("@pRecMode", req.RecipientMode),
                new("@pRoleCsv", roleCsv),
                new("@pUserCsv", userCsv),
                new("@pAddEmails", addEmails),
                new("@pRespectScope", req.RespectOfficerScope ? 1 : 0),
                new("@pSkipEmpty", req.SkipIfEmpty ? 1 : 0),
                new("@pNextRunUtc", nextRunUtc),
                new("@pUserId", userId)
            };

            if (req.Id > 0)
            {
                const string updateSql = @"
                    UPDATE bc_report_schedules
                    SET Name = @pName,
                        IsEnabled = @pEnabled,
                        ReportKind = @pKind,
                        SummaryReportKey = @pSumKey,
                        AttachmentFormat = @pFormat,
                        FilterJson = @pFilterJson,
                        DateWindowMode = @pDateWindow,
                        Frequency = @pFreq,
                        RunTimeIst = @pTimeIst,
                        DayOfWeek = @pDow,
                        DayOfMonth = @pDom,
                        IntervalMinutes = @pIntMin,
                        RecipientMode = @pRecMode,
                        RoleIdsCsv = @pRoleCsv,
                        UserIdsCsv = @pUserCsv,
                        AdditionalEmailsCsv = @pAddEmails,
                        RespectOfficerScope = @pRespectScope,
                        SkipIfEmpty = @pSkipEmpty,
                        NextRunUtc = @pNextRunUtc,
                        UpdatedBy = @pUserId,
                        UpdatedDate = UTC_TIMESTAMP()
                    WHERE Id = @pId AND DeletedDate IS NULL;";
                ExecuteNonQuery(updateSql, parameters);
                return req.Id;
            }

            const string insertSql = @"
                INSERT INTO bc_report_schedules
                (Name, IsEnabled, ReportKind, SummaryReportKey, AttachmentFormat, FilterJson, DateWindowMode,
                 Frequency, RunTimeIst, DayOfWeek, DayOfMonth, IntervalMinutes,
                 RecipientMode, RoleIdsCsv, UserIdsCsv, AdditionalEmailsCsv, RespectOfficerScope, SkipIfEmpty,
                 NextRunUtc, LastStatus, CreatedBy, CreatedDate)
                VALUES
                (@pName, @pEnabled, @pKind, @pSumKey, @pFormat, @pFilterJson, @pDateWindow,
                 @pFreq, @pTimeIst, @pDow, @pDom, @pIntMin,
                 @pRecMode, @pRoleCsv, @pUserCsv, @pAddEmails, @pRespectScope, @pSkipEmpty,
                 @pNextRunUtc, 'Pending', @pUserId, UTC_TIMESTAMP());
                SELECT LAST_INSERT_ID();";

            using var con = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand(insertSql, con) { CommandType = CommandType.Text, CommandTimeout = 60 };
            cmd.Parameters.AddRange(parameters.ToArray());
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void SetEnabled(int id, bool enabled, DateTime nextRunUtc, int userId)
        {
            const string sql = @"
                UPDATE bc_report_schedules
                SET IsEnabled = @pEnabled,
                    NextRunUtc = @pNextRunUtc,
                    UpdatedBy = @pUserId,
                    UpdatedDate = UTC_TIMESTAMP()
                WHERE Id = @pId AND DeletedDate IS NULL;";
            ExecuteNonQuery(sql, new List<MySqlParameter>
            {
                new("@pId", id),
                new("@pEnabled", enabled ? 1 : 0),
                new("@pNextRunUtc", nextRunUtc),
                new("@pUserId", userId)
            });
        }

        public void DeleteSchedule(int id, int userId)
        {
            const string sql = @"
                UPDATE bc_report_schedules
                SET DeletedDate = UTC_TIMESTAMP(),
                    IsEnabled = 0,
                    UpdatedBy = @pUserId,
                    UpdatedDate = UTC_TIMESTAMP()
                WHERE Id = @pId AND DeletedDate IS NULL;";
            ExecuteNonQuery(sql, new List<MySqlParameter>
            {
                new("@pId", id),
                new("@pUserId", userId)
            });
        }

        public List<ReportScheduleDto> ClaimDueSchedules(DateTime utcNow)
        {
            var claimed = new List<ReportScheduleDto>();
            using var con = new MySqlConnection(_connectionString);
            con.Open();
            using var tx = con.BeginTransaction();

            const string selectSql = @"
                SELECT *
                FROM bc_report_schedules
                WHERE IsEnabled = 1
                  AND DeletedDate IS NULL
                  AND NextRunUtc <= @pNow
                  AND LastStatus <> 'Running'
                ORDER BY NextRunUtc ASC
                LIMIT 10
                FOR UPDATE;";

            var dt = new DataTable();
            using (var cmd = new MySqlCommand(selectSql, con, tx) { CommandTimeout = 60 })
            {
                cmd.Parameters.AddWithValue("@pNow", utcNow);
                using var da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
            }

            if (dt.Rows.Count > 0)
            {
                var ids = new List<int>();
                foreach (DataRow dr in dt.Rows)
                {
                    var dto = MapSchedule(dr);
                    claimed.Add(dto);
                    ids.Add(dto.Id);
                }

                var paramNames = ids.Select((_, i) => $"@id{i}").ToList();
                string markSql = $"UPDATE bc_report_schedules SET LastStatus = 'Running' WHERE Id IN ({string.Join(",", paramNames)});";
                using var markCmd = new MySqlCommand(markSql, con, tx) { CommandTimeout = 60 };
                for (int i = 0; i < ids.Count; i++)
                    markCmd.Parameters.AddWithValue(paramNames[i], ids[i]);
                markCmd.ExecuteNonQuery();
            }

            tx.Commit();
            return claimed;
        }

        public void MarkRunning(int id)
        {
            ExecuteNonQuery("UPDATE bc_report_schedules SET LastStatus = 'Running' WHERE Id = @pId;",
                new List<MySqlParameter> { new("@pId", id) });
        }

        public void UpdateRunOutcome(int id, DateTime? nextRunUtc, string status, string message, DateTime lastRunUtc)
        {
            string trimmedMsg = string.IsNullOrEmpty(message)
                ? string.Empty
                : (message.Length > 490 ? message[..490] : message);

            string sql = nextRunUtc.HasValue
                ? @"UPDATE bc_report_schedules
                    SET NextRunUtc = @pNext, LastRunUtc = @pLast, LastStatus = @pStatus, LastMessage = @pMsg
                    WHERE Id = @pId;"
                : @"UPDATE bc_report_schedules
                    SET LastRunUtc = @pLast, LastStatus = @pStatus, LastMessage = @pMsg
                    WHERE Id = @pId;";

            var parms = new List<MySqlParameter>
            {
                new("@pId", id),
                new("@pLast", lastRunUtc),
                new("@pStatus", status),
                new("@pMsg", trimmedMsg)
            };
            if (nextRunUtc.HasValue)
                parms.Add(new("@pNext", nextRunUtc.Value));

            ExecuteNonQuery(sql, parms);
        }

        public void InsertLog(
            int scheduleId,
            string runBatchId,
            int? officerUserId,
            string recipientEmail,
            string format,
            string attachmentFileName,
            int rowCount,
            string status,
            string? errorMessage)
        {
            const string sql = @"
                INSERT INTO bc_report_schedule_logs
                (ScheduleId, RunBatchId, OfficerUserId, RecipientEmail, AttachmentFormat, AttachmentFileName, RowCount, Status, ErrorMessage, ExecutedUtc)
                VALUES
                (@pSchedId, @pBatch, @pUserId, @pEmail, @pFormat, @pFile, @pRows, @pStatus, @pErr, UTC_TIMESTAMP());";

            ExecuteNonQuery(sql, new List<MySqlParameter>
            {
                new("@pSchedId", scheduleId),
                new("@pBatch", runBatchId),
                new("@pUserId", officerUserId.HasValue ? officerUserId.Value : DBNull.Value),
                new("@pEmail", recipientEmail),
                new("@pFormat", format),
                new("@pFile", attachmentFileName ?? string.Empty),
                new("@pRows", rowCount),
                new("@pStatus", status),
                new("@pErr", (object?)errorMessage ?? DBNull.Value)
            });
        }

        public List<ReportScheduleLogDto> GetLogs(int scheduleId, int limit = 100)
        {
            const string sql = @"
                SELECT Id, ScheduleId, RunBatchId, OfficerUserId, RecipientEmail, AttachmentFormat, AttachmentFileName, RowCount, Status, IFNULL(ErrorMessage, '') AS ErrorMessage, ExecutedUtc
                FROM bc_report_schedule_logs
                WHERE ScheduleId = @pSchedId
                ORDER BY Id DESC
                LIMIT @pLimit;";

            var dt = ExecuteQuery(sql, new List<MySqlParameter>
            {
                new("@pSchedId", scheduleId),
                new("@pLimit", Math.Clamp(limit, 1, 500))
            });

            var list = new List<ReportScheduleLogDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
            {
                DateTime execUtc = DateTime.SpecifyKind(Convert.ToDateTime(dr["ExecutedUtc"]), DateTimeKind.Utc);
                DateTime execIst = execUtc.AddHours(5.5);
                list.Add(new ReportScheduleLogDto
                {
                    Id = Convert.ToInt64(dr["Id"]),
                    ScheduleId = Convert.ToInt32(dr["ScheduleId"]),
                    RunBatchId = dr["RunBatchId"]?.ToString() ?? string.Empty,
                    OfficerUserId = dr["OfficerUserId"] == DBNull.Value ? null : Convert.ToInt32(dr["OfficerUserId"]),
                    RecipientEmail = dr["RecipientEmail"]?.ToString() ?? string.Empty,
                    AttachmentFormat = dr["AttachmentFormat"]?.ToString() ?? string.Empty,
                    AttachmentFileName = dr["AttachmentFileName"]?.ToString() ?? string.Empty,
                    RowCount = Convert.ToInt32(dr["RowCount"]),
                    Status = dr["Status"]?.ToString() ?? string.Empty,
                    ErrorMessage = dr["ErrorMessage"]?.ToString() ?? string.Empty,
                    ExecutedIstDisplay = IstDateHelper.FormatExportTimestampIst(execIst)
                });
            }
            return list;
        }

        public List<ScheduleRoleDto> GetRoles()
        {
            const string sql = @"
                SELECT r.Id, r.RoleName, r.RoleCode,
                       COUNT(u.Id) AS OfficerCount
                FROM master_role r
                LEFT JOIN account_userdetails u
                  ON u.RoleId = r.Id AND u.DeletedDate IS NULL AND IFNULL(TRIM(u.Email), '') <> ''
                GROUP BY r.Id, r.RoleName, r.RoleCode
                ORDER BY r.Id;";

            var dt = ExecuteQuery(sql);
            var list = new List<ScheduleRoleDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new ScheduleRoleDto
                {
                    RoleId = Convert.ToInt32(dr["Id"]),
                    RoleName = dr["RoleName"]?.ToString() ?? string.Empty,
                    RoleCode = dr["RoleCode"]?.ToString() ?? string.Empty,
                    ActiveOfficerCount = Convert.ToInt32(dr["OfficerCount"])
                });
            }
            return list;
        }

        public List<ScheduleOfficerDto> GetActiveOfficers(List<int>? roleIds = null, List<int>? userIds = null)
        {
            var sb = new System.Text.StringBuilder(@"
                SELECT u.Id,
                       TRIM(CONCAT(IFNULL(u.FirstName, ''), ' ', IFNULL(u.LastName, ''))) AS FullName,
                       TRIM(u.Email) AS Email,
                       u.RoleId,
                       IFNULL(r.RoleName, '') AS RoleName,
                       u.IsSuperAdmin,
                       IFNULL(u.DistrictsIds, '') AS DistrictsIds
                FROM account_userdetails u
                LEFT JOIN master_role r ON r.Id = u.RoleId
                WHERE u.DeletedDate IS NULL
                  AND IFNULL(TRIM(u.Email), '') <> '' ");

            var parms = new List<MySqlParameter>();
            if (roleIds != null && roleIds.Count > 0)
            {
                var pNames = roleIds.Select((_, i) => $"@r{i}").ToList();
                sb.Append($" AND u.RoleId IN ({string.Join(",", pNames)}) ");
                for (int i = 0; i < roleIds.Count; i++)
                    parms.Add(new MySqlParameter(pNames[i], roleIds[i]));
            }
            if (userIds != null && userIds.Count > 0)
            {
                var pNames = userIds.Select((_, i) => $"@u{i}").ToList();
                sb.Append($" AND u.Id IN ({string.Join(",", pNames)}) ");
                for (int i = 0; i < userIds.Count; i++)
                    parms.Add(new MySqlParameter(pNames[i], userIds[i]));
            }
            sb.Append(" ORDER BY u.RoleId, FullName;");

            var dt = ExecuteQuery(sb.ToString(), parms);
            var list = new List<ScheduleOfficerDto>(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
            {
                string email = dr["Email"]?.ToString()?.Trim() ?? string.Empty;
                if (!email.Contains('@')) continue;

                list.Add(new ScheduleOfficerDto
                {
                    UserId = Convert.ToInt32(dr["Id"]),
                    FullName = dr["FullName"]?.ToString() ?? email,
                    Email = email,
                    RoleId = Convert.ToInt32(dr["RoleId"]),
                    RoleName = dr["RoleName"]?.ToString() ?? string.Empty,
                    IsSuperAdmin = Convert.ToBoolean(dr["IsSuperAdmin"]),
                    DistrictsCsv = dr["DistrictsIds"]?.ToString() ?? string.Empty
                });
            }
            return list;
        }

        private static ReportScheduleDto MapSchedule(DataRow dr)
        {
            string filterJson = dr["FilterJson"]?.ToString() ?? "{}";
            ReportScheduleFilterConfig filters;
            try
            {
                filters = JsonSerializer.Deserialize<ReportScheduleFilterConfig>(filterJson, JsonOpts) ?? new ReportScheduleFilterConfig();
            }
            catch
            {
                filters = new ReportScheduleFilterConfig();
            }

            DateTime nextUtc = DateTime.SpecifyKind(Convert.ToDateTime(dr["NextRunUtc"]), DateTimeKind.Utc);
            DateTime? lastUtc = dr["LastRunUtc"] == DBNull.Value
                ? null
                : DateTime.SpecifyKind(Convert.ToDateTime(dr["LastRunUtc"]), DateTimeKind.Utc);

            var dto = new ReportScheduleDto
            {
                Id = Convert.ToInt32(dr["Id"]),
                Name = dr["Name"]?.ToString() ?? string.Empty,
                IsEnabled = Convert.ToBoolean(dr["IsEnabled"]),
                ReportKind = dr["ReportKind"]?.ToString() ?? "member_detail",
                SummaryReportKey = dr["SummaryReportKey"] == DBNull.Value ? null : dr["SummaryReportKey"]?.ToString(),
                AttachmentFormat = dr["AttachmentFormat"]?.ToString() ?? "Excel",
                Filters = filters,
                DateWindowMode = dr["DateWindowMode"]?.ToString() ?? "all",
                Frequency = dr["Frequency"]?.ToString() ?? "Daily",
                RunTimeIst = dr["RunTimeIst"]?.ToString() ?? "08:00",
                DayOfWeek = dr["DayOfWeek"] == DBNull.Value ? null : Convert.ToInt32(dr["DayOfWeek"]),
                DayOfMonth = dr["DayOfMonth"] == DBNull.Value ? null : Convert.ToInt32(dr["DayOfMonth"]),
                IntervalMinutes = dr["IntervalMinutes"] == DBNull.Value ? null : Convert.ToInt32(dr["IntervalMinutes"]),
                RecipientMode = dr["RecipientMode"]?.ToString() ?? "ByRole",
                RoleIds = ParseIntCsv(dr["RoleIdsCsv"]?.ToString()),
                UserIds = ParseIntCsv(dr["UserIdsCsv"]?.ToString()),
                AdditionalEmailsCsv = dr["AdditionalEmailsCsv"]?.ToString() ?? string.Empty,
                RespectOfficerScope = Convert.ToBoolean(dr["RespectOfficerScope"]),
                SkipIfEmpty = Convert.ToBoolean(dr["SkipIfEmpty"]),
                NextRunUtc = nextUtc,
                LastRunUtc = lastUtc,
                NextRunIstDisplay = IstDateHelper.FormatExportTimestampIst(nextUtc.AddHours(5.5)),
                LastRunIstDisplay = lastUtc.HasValue ? IstDateHelper.FormatExportTimestampIst(lastUtc.Value.AddHours(5.5)) : "\u2014",
                LastStatus = dr["LastStatus"]?.ToString() ?? "Pending",
                LastMessage = dr["LastMessage"]?.ToString() ?? string.Empty
            };

            dto.CadenceDisplay = FormatCadence(dto);
            dto.ReportDisplay = FormatReportDisplay(dto);
            dto.RecipientSummary = FormatRecipientSummary(dto);
            return dto;
        }

        private static List<int> ParseIntCsv(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return new List<int>();
            return csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out int v) ? v : 0)
                .Where(v => v > 0)
                .Distinct()
                .ToList();
        }

        private static string FormatCadence(ReportScheduleDto d)
        {
            return d.Frequency switch
            {
                "IntervalMinutes" => $"Every {Math.Max(1, d.IntervalMinutes ?? 60)} min",
                "Weekly" => $"Weekly ({((DayOfWeek)Math.Clamp(d.DayOfWeek ?? 1, 0, 6))}) at {d.RunTimeIst} IST",
                "Monthly" => d.DayOfMonth == 0
                    ? $"Monthly (Last day) at {d.RunTimeIst} IST"
                    : $"Monthly (Day {d.DayOfMonth ?? 1}) at {d.RunTimeIst} IST",
                _ => $"Daily at {d.RunTimeIst} IST"
            };
        }

        private static string FormatReportDisplay(ReportScheduleDto d)
        {
            string kind = d.ReportKind switch
            {
                "scheme_detail" => "Scheme Details",
                "summary" => $"Summary ({d.SummaryReportKey ?? "district_counts"})",
                _ => "Beneficiary Details"
            };
            return $"{kind} · {d.AttachmentFormat}";
        }

        private static string FormatRecipientSummary(ReportScheduleDto d)
        {
            var parts = new List<string>();
            if (d.RecipientMode == "ByRole" && d.RoleIds.Count > 0)
                parts.Add($"{d.RoleIds.Count} role(s)");
            if (d.RecipientMode == "SpecificUsers" && d.UserIds.Count > 0)
                parts.Add($"{d.UserIds.Count} officer(s)");
            if (!string.IsNullOrWhiteSpace(d.AdditionalEmailsCsv))
            {
                int extra = d.AdditionalEmailsCsv.Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
                if (extra > 0) parts.Add($"+{extra} email(s)");
            }
            if (parts.Count == 0) parts.Add("No recipients");
            if (d.RespectOfficerScope) parts.Add("Scoped");
            return string.Join(" · ", parts);
        }
    }
}
