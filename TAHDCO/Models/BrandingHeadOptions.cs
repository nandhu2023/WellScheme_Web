namespace TAHDCO.Models
{
    /// <summary>Options for Views/Shared/_BrandingHead.cshtml (per layout).</summary>
    public class BrandingHeadOptions
    {
        /// <summary>Page title. When empty the configured browser tab title is used.</summary>
        public string? Title { get; set; }

        /// <summary>Meta description. When null the configured application description is used; empty = none.</summary>
        public string? Description { get; set; }


        /// <summary>Emit the theme colour variables and css/theme-dynamic.css.</summary>
        public bool IncludeTheme { get; set; } = true;
    }
}
