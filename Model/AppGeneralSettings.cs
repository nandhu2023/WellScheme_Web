using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using K = Model.Constants.GeneralConfigConstants;

namespace Model
{
    // =====================================================================
    // Company / application branding held in config_general.
    // Every company-specific value shown by the application is read from
    // here, so moving the application to another organisation only needs
    // the values in Settings > General Configuration to be changed.
    // =====================================================================

    public enum GeneralConfigFieldType
    {
        Text,
        TextArea,
        Url,
        Email,
        Image,
        Color
    }

    public class GeneralConfigField
    {
        public string Key { get; init; } = string.Empty;
        public string Label { get; init; } = string.Empty;
        public string Group { get; init; } = string.Empty;
        public string Hint { get; init; } = string.Empty;
        public GeneralConfigFieldType FieldType { get; init; } = GeneralConfigFieldType.Text;
        public bool IsMandatory { get; init; }
        public bool IsTamil { get; init; }
        /// <summary>Used when the row is missing or empty. Only theme colours have one; no company name is defaulted in code.</summary>
        public string DefaultValue { get; init; } = string.Empty;
        public int MaxLength { get; init; } = 250;
        public string AllowedExtensions { get; init; } = ".png,.jpg,.jpeg,.svg,.gif,.webp";
    }

    public static class GeneralConfigCatalog
    {
        public const string GroupTitles = "Application Titles & Branding Text";
        public const string GroupAssets = "Logos, Favicon & Loader Assets";
        public const string GroupFooter = "Footer & Contact Details";
        public const string GroupLanding = "Landing Page Hero Banner & Slider Configuration";
        public const string GroupTheme = "Theme Colours";

        private static readonly Regex ColorRegex = new Regex("^#[0-9a-fA-F]{6}$", RegexOptions.Compiled);
        private static readonly Regex AssetPathRegex = new Regex(@"^(https?://|/)[^'""<>()\\;\r\n]*$", RegexOptions.Compiled);
        private static readonly Regex UrlRegex = new Regex(@"^https?://[^'""<>\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s'""<>]+@[^@\s'""<>]+\.[^@\s'""<>]+$", RegexOptions.Compiled);

        public static readonly IReadOnlyList<GeneralConfigField> Fields = new List<GeneralConfigField>
        {
            // ---- Titles & branding text ----
            new() { Key = K.ApplicationTitle1, Group = GroupTitles, Label = "Application Title 1 (Primary)", IsMandatory = true, MaxLength = 100,
                    Hint = "Main brand title displayed in header navigation and logos." },
            new() { Key = K.ApplicationTitle1Tamil, Group = GroupTitles, Label = "Application Title 1 (Tamil)", IsTamil = true, MaxLength = 100,
                    Hint = "Tamil version of the short name. Falls back to the English value." },
            new() { Key = K.ApplicationTitle2, Group = GroupTitles, Label = "Application Title 2 (Subtitle)", IsMandatory = true, MaxLength = 250,
                    Hint = "Official organization name or descriptive subtitle." },
            new() { Key = K.ApplicationTitle2Tamil, Group = GroupTitles, Label = "Application Title 2 (Tamil)", IsTamil = true, MaxLength = 250,
                    Hint = "Tamil version of the organisation name. Falls back to the English value." },
            new() { Key = K.ApplicationTitle3, Group = GroupTitles, Label = "Application Title 3 (Page/Tab Title)", IsMandatory = true, MaxLength = 150,
                    Hint = "Default browser tab title and portal branding banner." },
            new() { Key = K.ApplicationPrefix, Group = GroupTitles, Label = "Application Number Prefix", IsMandatory = true, MaxLength = 20,
                    Hint = "Prefix for generated application IDs (e.g. PREFIX-2026-...). Existing numbers are not changed." },
            new() { Key = K.MetaDescription, Group = GroupTitles, Label = "Application Description", FieldType = GeneralConfigFieldType.TextArea, MaxLength = 500,
                    Hint = "Description used for search engines (meta description)." },

            // ---- Logos & assets ----
            new() { Key = K.ApplicationLogo, Group = GroupAssets, Label = "Application Logo", FieldType = GeneralConfigFieldType.Image, IsMandatory = true,
                    Hint = "Main application logo (mobile header). PNG, JPG, SVG, GIF, WEBP (max 5MB)." },
            new() { Key = K.HeaderLeftLogo, Group = GroupAssets, Label = "Header Left Logo", FieldType = GeneralConfigFieldType.Image,
                    Hint = "Government / partner logo on public, login and print headers." },
            new() { Key = K.HeaderRightLogo, Group = GroupAssets, Label = "Header Right Logo", FieldType = GeneralConfigFieldType.Image,
                    Hint = "Corporate / brand logo on public, eligibility and print headers." },
            new() { Key = K.SidebarLogo, Group = GroupAssets, Label = "Sidebar Logo", FieldType = GeneralConfigFieldType.Image,
                    Hint = "Logo displayed in the top-left corner of the staff header/sidebar." },
            new() { Key = K.LoginLogo, Group = GroupAssets, Label = "Login Page Logo", FieldType = GeneralConfigFieldType.Image,
                    Hint = "Right-hand logo on the business login pages. Uses the Header Right Logo when empty." },
            new() { Key = K.FooterLogo, Group = GroupAssets, Label = "Footer Logo", FieldType = GeneralConfigFieldType.Image,
                    Hint = "Optional logo shown above the footer text." },
            new() { Key = K.Favicon, Group = GroupAssets, Label = "Favicon (.ico, .png)", FieldType = GeneralConfigFieldType.Image, IsMandatory = true,
                    AllowedExtensions = ".ico,.png", Hint = "Browser tab icon (.ico or .png)." },
            new() { Key = K.ApplicationLoaderLogo, Group = GroupAssets, Label = "Application Loader Logo", FieldType = GeneralConfigFieldType.Image,
                    Hint = "GIF, PNG or SVG loading animation. When empty the default animated loader is used." },

            // ---- Footer & contact ----
            new() { Key = K.FooterContent, Group = GroupFooter, Label = "Footer Content / Copyright Information (HTML Supported)", FieldType = GeneralConfigFieldType.TextArea, MaxLength = 2000,
                    Hint = "Placeholders: {YEAR}, {SHORT_NAME}, {SHORT_NAME_TA}, {ORG_NAME}, {ORG_NAME_TA}, {PHONE}, {EMAIL}." },
            new() { Key = K.FooterContentTamil, Group = GroupFooter, Label = "Footer Content (Tamil, HTML Supported)", FieldType = GeneralConfigFieldType.TextArea, IsTamil = true, MaxLength = 2000,
                    Hint = "Tamil footer. Falls back to the English footer when empty." },
            new() { Key = K.FooterEnquiry, Group = GroupFooter, Label = "Enquiry Line (HTML Supported)", MaxLength = 500,
                    Hint = "Shown under the footer text. {CONTACT} = phone | email; {PHONE}, {EMAIL} also work. Leave empty to hide the line." },
            new() { Key = K.FooterEnquiryTamil, Group = GroupFooter, Label = "Enquiry Line (Tamil, HTML Supported)", IsTamil = true, MaxLength = 500,
                    Hint = "Tamil enquiry line. Falls back to the English line when empty." },
            new() { Key = K.FooterEmail, Group = GroupFooter, Label = "Footer Email", FieldType = GeneralConfigFieldType.Email, MaxLength = 150,
                    Hint = "Displayed on footers and support contact sections ({EMAIL})." },
            new() { Key = K.FooterPhone, Group = GroupFooter, Label = "Footer Phone", MaxLength = 50,
                    Hint = "Contact phone number displayed in public layouts ({PHONE})." },
            new() { Key = K.DevelopedBy, Group = GroupFooter, Label = "Developed By", MaxLength = 150,
                    Hint = "Developer or provider company. The \"Developed by\" line is hidden when empty." },
            new() { Key = K.DevelopedByUrl, Group = GroupFooter, Label = "Developed By URL", FieldType = GeneralConfigFieldType.Url, MaxLength = 250,
                    Hint = "Website URL of the developer (must include http:// or https://)." },

            // ---- Landing page ----
            new() { Key = K.HeroTitle, Group = GroupLanding, Label = "Hero Banner Title (English)", MaxLength = 250,
                    Hint = "Main headline on the landing page hero slider." },
            new() { Key = K.HeroTitleTamil, Group = GroupLanding, Label = "Hero Banner Title (Tamil)", IsTamil = true, MaxLength = 250,
                    Hint = "Tamil translation of the main headline." },
            new() { Key = K.HeroSubtitle, Group = GroupLanding, Label = "Hero Banner Subtitle (English)", MaxLength = 250,
                    Hint = "Subtitle text under the main headline." },
            new() { Key = K.HeroSubtitleTamil, Group = GroupLanding, Label = "Hero Banner Subtitle (Tamil)", IsTamil = true, MaxLength = 250,
                    Hint = "Tamil translation of the subtitle." },
            new() { Key = K.SliderImage1, Group = GroupLanding, Label = "Slider Image 1", FieldType = GeneralConfigFieldType.Image, Hint = "Slide 1 banner image." },
            new() { Key = K.SliderImage2, Group = GroupLanding, Label = "Slider Image 2", FieldType = GeneralConfigFieldType.Image, Hint = "Slide 2 banner image." },
            new() { Key = K.SliderImage3, Group = GroupLanding, Label = "Slider Image 3", FieldType = GeneralConfigFieldType.Image, Hint = "Slide 3 banner image." },

            // ---- Theme colours: 3 colours drive every layout (shades are derived automatically) ----
            new() { Key = K.ThemePrimary, Group = GroupTheme, Label = "Primary Colour", FieldType = GeneralConfigFieldType.Color, DefaultValue = "#063553",
                    Hint = "Header, sidebar, buttons, headings, landing page title and Apply Now buttons." },
            new() { Key = K.ThemeSecondary, Group = GroupTheme, Label = "Secondary Colour (Hover / Active)", FieldType = GeneralConfigFieldType.Color, DefaultValue = "#0b4368",
                    Hint = "Menu hover and active background, expanded menu, button gradients." },
            new() { Key = K.ThemeAccent, Group = GroupTheme, Label = "Accent Colour (Highlight)", FieldType = GeneralConfigFieldType.Color, DefaultValue = "#86c043",
                    Hint = "Active menu marker, sub-menu highlight, header lines, button hover, hero line." },
        };

        private static readonly Dictionary<string, GeneralConfigField> FieldMap =
            Fields.ToDictionary(f => f.Key, StringComparer.OrdinalIgnoreCase);

        public static readonly IReadOnlyList<string> Groups = new[] { GroupTitles, GroupAssets, GroupFooter, GroupLanding, GroupTheme };

        public static GeneralConfigField? Find(string? key) =>
            key != null && FieldMap.TryGetValue(key.Trim(), out var f) ? f : null;

        public static bool IsBrandingKey(string? key) => Find(key) != null;

        /// <summary>Validates a value for a branding key. Returns an error message, or null when valid.</summary>
        public static string? Validate(GeneralConfigField field, string? value)
        {
            value = (value ?? string.Empty).Trim();

            if (value.Length == 0)
            {
                if (field.FieldType == GeneralConfigFieldType.Color) return null; // empty = reset to default
                return field.IsMandatory ? $"{field.Label} is mandatory." : null;
            }
            if (value.Length > field.MaxLength && field.FieldType != GeneralConfigFieldType.Image)
                return $"{field.Label} must be {field.MaxLength} characters or less.";

            switch (field.FieldType)
            {
                case GeneralConfigFieldType.Color:
                    return ColorRegex.IsMatch(value) ? null : $"{field.Label} must be a colour in #RRGGBB format.";
                case GeneralConfigFieldType.Image:
                    return AssetPathRegex.IsMatch(value) && value.Length <= 500 ? null : $"{field.Label} must be a site path starting with / or an http(s) URL.";
                case GeneralConfigFieldType.Url:
                    return UrlRegex.IsMatch(value) ? null : $"{field.Label} must start with http:// or https://.";
                case GeneralConfigFieldType.Email:
                    return EmailRegex.IsMatch(value) ? null : $"{field.Label} is not a valid email address.";
                default:
                    if (field.Key == K.ApplicationPrefix && !Regex.IsMatch(value, "^[A-Za-z0-9_-]+$"))
                        return "Application Number Prefix may contain only letters, numbers, '-' and '_'.";
                    return null;
            }
        }
    }

    /// <summary>Read-only snapshot of the branding values.</summary>
    public class AppGeneralSettings
    {
        private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

        public static readonly AppGeneralSettings Empty = new AppGeneralSettings();

        public AppGeneralSettings() { }

        public AppGeneralSettings(IEnumerable<GeneralConfigurationModel>? rows)
        {
            if (rows == null) return;
            foreach (var row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.ConfigKey)) continue;
                _values[row.ConfigKey.Trim()] = (row.ConfigValue ?? string.Empty).Trim();
            }
        }

        /// <summary>Configured value, or the catalogue default (colours only), or empty.</summary>
        public string Get(string key)
        {
            if (_values.TryGetValue(key, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return GeneralConfigCatalog.Find(key)?.DefaultValue ?? string.Empty;
        }

        public string Raw(string key) => _values.TryGetValue(key, out var v) ? v : string.Empty;

        private static string Or(string value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value;

        // ---- Titles & text ----
        public string ShortName => Get(K.ApplicationTitle1);
        public string ShortNameTamil => Or(Get(K.ApplicationTitle1Tamil), ShortName);
        public string OrganizationName => Get(K.ApplicationTitle2);
        public string OrganizationNameTamil => Or(Get(K.ApplicationTitle2Tamil), OrganizationName);
        public string TabTitle => Or(Get(K.ApplicationTitle3), ShortName);
        public string ApplicationPrefix => Get(K.ApplicationPrefix);
        public string MetaDescription => Get(K.MetaDescription);

        // ---- Logos & assets ----
        public string ApplicationLogo => Get(K.ApplicationLogo);
        public string HeaderLeftLogo => Get(K.HeaderLeftLogo);
        public string HeaderRightLogo => Get(K.HeaderRightLogo);
        public string SidebarLogo => Get(K.SidebarLogo);
        public string LoginLogo => Or(Get(K.LoginLogo), HeaderRightLogo);
        public string FooterLogo => Get(K.FooterLogo);
        public string Favicon => Get(K.Favicon);
        public string LoaderImage => Get(K.ApplicationLoaderLogo);

        // ---- Footer ----
        public string FooterEmail => Get(K.FooterEmail);
        public string FooterPhone => Get(K.FooterPhone);
        public string DevelopedBy => Get(K.DevelopedBy);
        public string DevelopedByUrl => Get(K.DevelopedByUrl);

        // ---- Landing page ----
        public string HeroTitle => Get(K.HeroTitle);
        public string HeroTitleTamil => Or(Get(K.HeroTitleTamil), HeroTitle);
        public string HeroSubtitle => Get(K.HeroSubtitle);
        public string HeroSubtitleTamil => Or(Get(K.HeroSubtitleTamil), HeroSubtitle);

        public IReadOnlyList<string> SliderImages =>
            new[] { Get(K.SliderImage1), Get(K.SliderImage2), Get(K.SliderImage3) }
                .Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

        /// <summary>Replaces the supported placeholders in admin-entered text.</summary>
        public string ApplyTokens(string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text
                .Replace("{CONTACT}", FooterContact)
                .Replace("{YEAR}", DateTime.Now.ToString("yyyy"))
                .Replace("{SHORT_NAME_TA}", ShortNameTamil)
                .Replace("{SHORT_NAME}", ShortName)
                .Replace("{ORG_NAME_TA}", OrganizationNameTamil)
                .Replace("{ORG_NAME}", OrganizationName)
                .Replace("{PHONE}", FooterPhone)
                .Replace("{EMAIL}", FooterEmail);
        }

        /// <summary>Footer HTML with placeholders resolved (admin-entered, rendered as HTML).</summary>
        public string FooterHtml(bool tamil = false) =>
            ApplyTokens(tamil ? Or(Get(K.FooterContentTamil), Get(K.FooterContent)) : Get(K.FooterContent));

        /// <summary>Footer phone and email joined with " | " (whichever are configured).</summary>
        public string FooterContact =>
            string.Join(" | ", new[] { FooterPhone, FooterEmail }.Where(x => !string.IsNullOrWhiteSpace(x)));

        /// <summary>Enquiry line under the footer, placeholders resolved; empty when not configured.</summary>
        public string EnquiryHtml(bool tamil = false) =>
            ApplyTokens(tamil ? Or(Get(K.FooterEnquiryTamil), Get(K.FooterEnquiry)) : Get(K.FooterEnquiry)).Trim();

        /// <summary>
        /// CSS custom properties for the theme: the 3 configured colours (validated #RRGGBB)
        /// plus shades derived from them, so every layout uses one consistent palette.
        /// </summary>
        public IEnumerable<KeyValuePair<string, string>> ThemeVariables
        {
            get
            {
                string primary = ThemeColor(K.ThemePrimary);
                string secondary = ThemeColor(K.ThemeSecondary);
                string accent = ThemeColor(K.ThemeAccent);
                return new List<KeyValuePair<string, string>>
                {
                    new("--theme-primary", primary),
                    new("--theme-primary-dark", Shade(primary, -0.30)),
                    new("--theme-primary-soft", Shade(primary, 0.88)),
                    new("--theme-primary-rgb", Rgb(primary)),
                    new("--theme-secondary", secondary),
                    new("--theme-accent", accent),
                    new("--theme-accent-dark", Shade(accent, -0.25)),
                    new("--theme-accent-soft", Shade(accent, 0.88)),
                    new("--theme-accent-rgb", Rgb(accent)),
                };
            }
        }

        public string ThemeColor(string key)
        {
            string v = Get(key);
            return Regex.IsMatch(v, "^#[0-9a-fA-F]{6}$") ? v.ToLowerInvariant() : (GeneralConfigCatalog.Find(key)?.DefaultValue ?? "#000000");
        }

        /// <summary>amount &lt; 0 darkens towards black, &gt; 0 lightens towards white (0..1).</summary>
        public static string Shade(string hex, double amount)
        {
            int[] c = { Convert.ToInt32(hex.Substring(1, 2), 16), Convert.ToInt32(hex.Substring(3, 2), 16), Convert.ToInt32(hex.Substring(5, 2), 16) };
            for (int i = 0; i < 3; i++)
            {
                double v = amount < 0 ? c[i] * (1 + amount) : c[i] + (255 - c[i]) * amount;
                c[i] = (int)Math.Round(Math.Max(0, Math.Min(255, v)));
            }
            return $"#{c[0]:x2}{c[1]:x2}{c[2]:x2}";
        }

        private static string Rgb(string hex) =>
            $"{Convert.ToInt32(hex.Substring(1, 2), 16)}, {Convert.ToInt32(hex.Substring(3, 2), 16)}, {Convert.ToInt32(hex.Substring(5, 2), 16)}";
    }

    /// <summary>
    /// Static access to the current branding for code that has no dependency
    /// injection (BAL email texts, model attribute labels). The web project
    /// sets <see cref="SettingsProvider"/> at start-up.
    /// </summary>
    public static class BrandContext
    {
        public static Func<AppGeneralSettings>? SettingsProvider { get; set; }

        public static AppGeneralSettings Current
        {
            get
            {
                try { return SettingsProvider?.Invoke() ?? AppGeneralSettings.Empty; }
                catch { return AppGeneralSettings.Empty; }
            }
        }

        public static string ShortName => Current.ShortName;
    }

    /// <summary>
    /// Field labels / validation messages that contain the organisation name.
    /// Used through [Display(ResourceType = typeof(BrandLabels))] and
    /// [Required(ErrorMessageResourceType = typeof(BrandLabels))], which are
    /// read each time a page renders, so they follow General Configuration.
    /// </summary>
    public static class BrandLabels
    {
        private static string S => BrandContext.ShortName;

        public static string EducationLoanAvailedDetails =>
            $"Details of Education loans, if any already availed for the student or any member(s) of the family from {S} or any other Bank/ Financial institution:";
        public static string PropertyTitleRegNo => $"Property Title To {S} Reg No";
        public static string AvailedAssistance => $"Have you availed any assistance from {S}";
        public static string ApplicantAvailedAssistance => $"Is Applicant availed any Assistance from {S} ";
        public static string ApplicantAvailedAssistanceRequired => $"Please select Is Applicant availed any Assistance from {S} ";
        public static string RefNo => $"{S} Ref. No";
    }
}
