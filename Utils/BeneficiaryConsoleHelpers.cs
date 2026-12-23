using System.Globalization;
using System.Text.RegularExpressions;

namespace Utils
{
    /// <summary>
    /// Privacy masking and identifier normalisation rules (BR-08, BR-10).
    /// </summary>
    public static class BeneficiaryPrivacyHelper
    {
        private static readonly Regex NonDigits = new(@"[^\d]", RegexOptions.Compiled);

        public static string DigitsOnly(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return NonDigits.Replace(value.Trim(), string.Empty);
        }

        public static string NormaliseMobile10(string? raw)
        {
            string digits = DigitsOnly(raw);
            if (digits.Length == 12 && digits.StartsWith("91", StringComparison.Ordinal))
                digits = digits[2..];
            else if (digits.Length == 11 && digits.StartsWith("0", StringComparison.Ordinal))
                digits = digits[1..];

            return digits.Length == 10 ? digits : string.Empty;
        }

        public static string NormaliseAadhaar12(string? raw)
        {
            string digits = DigitsOnly(raw);
            return digits.Length == 12 ? digits : string.Empty;
        }

        public static string MaskAadhaar(string? raw, bool maskEnabled, string emptyFallback = "Not provided")
        {
            if (string.IsNullOrWhiteSpace(raw)) return emptyFallback;
            string digits = DigitsOnly(raw);
            if (digits.Length < 4) return maskEnabled ? new string('X', digits.Length) : raw.Trim();
            string last4 = digits[^4..];
            if (!maskEnabled)
            {
                return digits.Length == 12
                    ? $"{digits[..4]} {digits.Substring(4, 4)} {last4}"
                    : raw.Trim();
            }
            return $"XXXX XXXX {last4}";
        }

        public static string MaskMobile(string? raw, bool maskEnabled, string emptyFallback = "Not provided")
        {
            if (string.IsNullOrWhiteSpace(raw)) return emptyFallback;
            string digits = NormaliseMobile10(raw);
            if (string.IsNullOrEmpty(digits)) digits = DigitsOnly(raw);
            if (digits.Length < 4) return maskEnabled ? new string('X', digits.Length) : raw.Trim();
            if (!maskEnabled) return digits;
            return new string('X', Math.Max(6, digits.Length - 4)) + digits[^4..];
        }

        public static string MaskBankAccount(string? raw, bool maskEnabled, string emptyFallback = "Not provided")
        {
            if (string.IsNullOrWhiteSpace(raw)) return emptyFallback;
            string trimmed = raw.Trim();
            if (!maskEnabled || trimmed.Length <= 4) return trimmed;
            return new string('X', trimmed.Length - 4) + trimmed[^4..];
        }
    }

    /// <summary>
    /// IST (+05:30) date, financial year (1 Apr - 31 Mar), and UI-04/UI-09 formatting helpers.
    /// </summary>
    public static class IstDateHelper
    {
        private static readonly TimeSpan IstOffset = TimeSpan.FromHours(5.5);

        public static DateTime NowIst() => DateTime.UtcNow.Add(IstOffset);

        public static DateTime TodayIst() => NowIst().Date;

        public static int MaxAllowedYear() => NowIst().Year + 25;

        public static (DateTime Start, DateTime End) GetFinancialYearRange(int openingYear)
        {
            var start = new DateTime(openingYear, 4, 1, 0, 0, 0);
            var end = new DateTime(openingYear + 1, 3, 31, 23, 59, 59);
            return (start, end);
        }

        public static int GetFinancialYearOpeningYear(DateTime date)
            => date.Month >= 4 ? date.Year : date.Year - 1;

        public static string FormatFinancialYearLabel(int openingYear)
            => $"{openingYear}\u2013{(openingYear + 1) % 100:D2}";

        public static string FormatDisplayDate(DateTime? dt, string emptyFallback = "\u2014")
            => dt.HasValue ? dt.Value.ToString("d MMM yyyy", CultureInfo.InvariantCulture) : emptyFallback;

        public static string FormatExportTimestampIst(DateTime? utcOrIst = null)
        {
            var ist = utcOrIst ?? NowIst();
            return $"{ist.ToString("dd MMM yyyy, HH:mm", CultureInfo.InvariantCulture)} IST";
        }

        public static bool TryParseInputDate(string? text, out DateTime parsed, out string error)
        {
            parsed = default;
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(text)) return true;

            string trimmed = text.Trim();
            if (!Regex.IsMatch(trimmed, @"^\d{2}-\d{2}-\d{4}$") && !Regex.IsMatch(trimmed, @"^\d{4}-\d{2}-\d{2}$"))
            {
                error = "Enter the whole date: day, month and a four-digit year.";
                return false;
            }

            string[] parts = trimmed.Contains('-') ? trimmed.Split('-') : Array.Empty<string>();
            int year = trimmed.Length == 10 && trimmed[4] == '-'
                ? int.Parse(parts[0], CultureInfo.InvariantCulture)
                : int.Parse(parts[2], CultureInfo.InvariantCulture);

            int maxYear = MaxAllowedYear();
            if (year < 1900 || year > maxYear)
            {
                error = $"Enter a year from 1900 to {maxYear}.";
                return false;
            }

            string format = trimmed[4] == '-' ? "yyyy-MM-dd" : "dd-MM-yyyy";
            if (!DateTime.TryParseExact(trimmed, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                error = "Enter a valid date.";
                return false;
            }
            return true;
        }
    }

    public enum SearchTokenKind
    {
        Text,
        Mobile,
        Aadhaar,
        ApplicationNo,
        Pincode,
        TncwwbId,
        Number,
        NotProvided
    }

    public sealed class ParsedSearchToken
    {
        public string Raw { get; set; } = string.Empty;
        public string Normalised { get; set; } = string.Empty;
        public SearchTokenKind Kind { get; set; }
        public string? Warning { get; set; }
        public string? SuggestedRewrite { get; set; }
    }

    public sealed class SearchParseResult
    {
        public List<ParsedSearchToken> Tokens { get; set; } = new();
        public bool TruncatedToMax { get; set; }
        public int OriginalCount { get; set; }
        public bool IsNotProvidedOnly { get; set; }
    }

    /// <summary>
    /// Universal search parser supporting single queries and multi-value pasted lists (MDS-02 to MDS-12).
    /// </summary>
    public static class SearchTokenParser
    {
        public const int MaxMultiValues = 50;

        private static readonly Regex SeparatorRegex = new(@"[,;\r\n\t|]+", RegexOptions.Compiled);
        private static readonly Regex AppNoRegex = new(@"^[A-Za-z]{2,}[A-Za-z0-9/\-]{4,}$", RegexOptions.Compiled);
        private static readonly Regex FivePlusFiveRegex = new(@"^(\d{5})\s+(\d{5})$", RegexOptions.Compiled);
        private static readonly Regex FourFourFourRegex = new(@"^(\d{4})\s+(\d{4})\s+(\d{4})$", RegexOptions.Compiled);
        private static readonly Regex DigitsRegex = new(@"^\d+$", RegexOptions.Compiled);
        private static readonly Regex MixedIdAndNameRegex = new(@"^([A-Za-z0-9/\-]{6,})\s+([A-Za-z][A-Za-z\s]+)$", RegexOptions.Compiled);

        public static SearchParseResult Parse(string? query)
        {
            var result = new SearchParseResult();
            if (string.IsNullOrWhiteSpace(query)) return result;

            string trimmed = query.Trim();
            if (string.Equals(trimmed, "Not provided", StringComparison.OrdinalIgnoreCase))
            {
                result.IsNotProvidedOnly = true;
                result.Tokens.Add(new ParsedSearchToken
                {
                    Raw = trimmed,
                    Normalised = "NOT_PROVIDED",
                    Kind = SearchTokenKind.NotProvided
                });
                return result;
            }

            // First split on explicit multi-value separators (, ; newline tab pipe)
            var segments = SeparatorRegex.Split(trimmed)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            var expanded = new List<string>();
            foreach (string seg in segments)
            {
                if (FivePlusFiveRegex.IsMatch(seg) || FourFourFourRegex.IsMatch(seg))
                {
                    expanded.Add(seg);
                    continue;
                }

                // If space-separated segments look like multiple identifiers (numbers/codes), split them
                string[] words = seg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (words.Length > 1 && words.All(w => LooksLikeIdentifier(w) || DigitsRegex.IsMatch(w)))
                {
                    expanded.AddRange(words);
                }
                else
                {
                    expanded.Add(seg);
                }
            }

            var finalTokens = new List<ParsedSearchToken>();
            foreach (string item in expanded)
            {
                if (string.Equals(item, "Not provided", StringComparison.OrdinalIgnoreCase))
                    continue; // MDS-09: skipped inside a list of values

                // Check run-together mobiles (20 digits) or Aadhaars (24 digits)
                string cleanDigits = BeneficiaryPrivacyHelper.DigitsOnly(item);
                if (DigitsRegex.IsMatch(item.Replace(" ", "")) && (cleanDigits.Length == 20 || cleanDigits.Length == 22 || cleanDigits.Length == 24))
                {
                    var split = TrySplitRunTogetherDigits(cleanDigits);
                    if (split.Count > 1)
                    {
                        finalTokens.AddRange(split);
                        continue;
                    }
                }

                finalTokens.Add(ClassifySingle(item));
            }

            result.OriginalCount = finalTokens.Count;
            if (finalTokens.Count > MaxMultiValues)
            {
                result.TruncatedToMax = true;
                result.Tokens = finalTokens.Take(MaxMultiValues).ToList();
            }
            else
            {
                result.Tokens = finalTokens;
            }

            return result;
        }

        private static bool LooksLikeIdentifier(string token)
        {
            if (token.Length >= 6 && DigitsRegex.IsMatch(token)) return true;
            if (token.Contains('/') && token.Length >= 6) return true;
            if (token.StartsWith("+91", StringComparison.Ordinal) && token.Length >= 12) return true;
            return false;
        }

        private static List<ParsedSearchToken> TrySplitRunTogetherDigits(string digits)
        {
            var list = new List<ParsedSearchToken>();
            if (digits.Length == 20 && IsValidMobileStart(digits[..10]) && IsValidMobileStart(digits[10..]))
            {
                list.Add(ClassifySingle(digits[..10]));
                list.Add(ClassifySingle(digits[10..]));
                return list;
            }
            if (digits.Length == 24)
            {
                list.Add(ClassifySingle(digits[..12]));
                list.Add(ClassifySingle(digits[12..]));
                return list;
            }
            return list;
        }

        private static bool IsValidMobileStart(string tenDigits)
            => tenDigits.Length == 10 && tenDigits[0] >= '6' && tenDigits[0] <= '9';

        private static ParsedSearchToken ClassifySingle(string raw)
        {
            string trimmed = raw.Trim();
            if (FivePlusFiveRegex.IsMatch(trimmed))
            {
                string m = BeneficiaryPrivacyHelper.NormaliseMobile10(trimmed);
                return new ParsedSearchToken { Raw = trimmed, Normalised = m, Kind = SearchTokenKind.Mobile };
            }

            if (FourFourFourRegex.IsMatch(trimmed))
            {
                string a = BeneficiaryPrivacyHelper.NormaliseAadhaar12(trimmed);
                return new ParsedSearchToken { Raw = trimmed, Normalised = a, Kind = SearchTokenKind.Aadhaar };
            }

            string digits = BeneficiaryPrivacyHelper.DigitsOnly(trimmed);
            bool onlyDigitsOrPhonePunct = Regex.IsMatch(trimmed, @"^[\+\d\s\-]+$");
            if (onlyDigitsOrPhonePunct && digits.Length > 0)
            {
                string mobile = BeneficiaryPrivacyHelper.NormaliseMobile10(trimmed);
                if (!string.IsNullOrEmpty(mobile))
                    return new ParsedSearchToken { Raw = trimmed, Normalised = mobile, Kind = SearchTokenKind.Mobile };

                if (digits.Length == 12)
                    return new ParsedSearchToken { Raw = trimmed, Normalised = digits, Kind = SearchTokenKind.Aadhaar };

                if (digits.Length == 6)
                    return new ParsedSearchToken { Raw = trimmed, Normalised = digits, Kind = SearchTokenKind.Pincode };

                return new ParsedSearchToken { Raw = trimmed, Normalised = digits, Kind = SearchTokenKind.Number };
            }

            if (trimmed.Contains('/') && AppNoRegex.IsMatch(trimmed))
            {
                return new ParsedSearchToken
                {
                    Raw = trimmed,
                    Normalised = trimmed.ToUpperInvariant(),
                    Kind = SearchTokenKind.ApplicationNo
                };
            }

            var mixedMatch = MixedIdAndNameRegex.Match(trimmed);
            if (mixedMatch.Success && (mixedMatch.Groups[1].Value.Contains('/') || mixedMatch.Groups[1].Value.Any(char.IsDigit)))
            {
                return new ParsedSearchToken
                {
                    Raw = trimmed,
                    Normalised = trimmed,
                    Kind = SearchTokenKind.Text,
                    Warning = "This value combines an identifier and a name, so it won't match as one phrase.",
                    SuggestedRewrite = $"{mixedMatch.Groups[1].Value}, {mixedMatch.Groups[2].Value}"
                };
            }

            return new ParsedSearchToken
            {
                Raw = trimmed,
                Normalised = trimmed,
                Kind = SearchTokenKind.Text
            };
        }
    }
}
