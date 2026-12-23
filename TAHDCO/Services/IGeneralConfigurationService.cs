using Microsoft.AspNetCore.Http;
using Model;
using System.Threading.Tasks;

namespace TAHDCO.Services
{
    public interface IGeneralConfigurationService
    {
        /// <summary>Current branding values (cached, refreshed after every save).</summary>
        AppGeneralSettings GetSettings();

        void RefreshCache();

        /// <summary>Validates and saves one branding value. Returns an error message, or null on success.</summary>
        string? SaveSetting(string configKey, string? configValue, int userId);

        /// <summary>Stores an uploaded branding image and saves its path. Returns (error, url).</summary>
        Task<(string? Error, string? Url)> UploadBrandingFileAsync(IFormFile? file, string configKey, int userId);
    }
}
