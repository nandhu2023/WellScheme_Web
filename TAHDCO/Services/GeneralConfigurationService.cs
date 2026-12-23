using BAL;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Model;
using Serilog;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TAHDCO.Services
{
    /// <summary>
    /// Reads / writes the branding values stored in config_general (the existing
    /// General Configuration table) and caches them for the layouts.
    /// </summary>
    public class GeneralConfigurationService : IGeneralConfigurationService
    {
        private const string CacheKey = "APP_GENERAL_SETTINGS_CACHE";
        private const long MaxUploadBytes = 5 * 1024 * 1024;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
        private static readonly object CacheLock = new object();

        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;
        private readonly string _connectionString;

        public GeneralConfigurationService(IConfiguration config, IWebHostEnvironment env, IMemoryCache cache)
        {
            _env = env;
            _cache = cache;
            _connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public AppGeneralSettings GetSettings()
        {
            if (_cache.TryGetValue(CacheKey, out AppGeneralSettings? cached) && cached != null)
            {
                return cached;
            }

            lock (CacheLock)
            {
                if (_cache.TryGetValue(CacheKey, out cached) && cached != null)
                {
                    return cached;
                }
                try
                {
                    SettingsBAL bal = new SettingsBAL(_connectionString, 0);
                    AppGeneralSettings settings = new AppGeneralSettings(bal.GetGeneralConfig());
                    _cache.Set(CacheKey, settings, CacheDuration);
                    return settings;
                }
                catch (Exception ex)
                {
                    // Never break a page because branding could not be read; retry on the next request.
                    Log.Error(ex, "Unable to load General Configuration branding values");
                    return AppGeneralSettings.Empty;
                }
            }
        }

        public void RefreshCache()
        {
            _cache.Remove(CacheKey);
        }

        public string? SaveSetting(string configKey, string? configValue, int userId)
        {
            GeneralConfigField? field = GeneralConfigCatalog.Find(configKey);
            if (field == null)
            {
                return "Unknown configuration key.";
            }

            string value = (configValue ?? string.Empty).Trim();
            if (field.FieldType == GeneralConfigFieldType.Color)
            {
                value = value.ToLowerInvariant();
            }

            string? error = GeneralConfigCatalog.Validate(field, value);
            if (error != null)
            {
                return error;
            }

            SettingsBAL bal = new SettingsBAL(_connectionString, userId);
            bal.SaveGeneralConfigByKey(field.Key, value);
            RefreshCache();
            return null;
        }

        public async Task<(string? Error, string? Url)> UploadBrandingFileAsync(IFormFile? file, string configKey, int userId)
        {
            GeneralConfigField? field = GeneralConfigCatalog.Find(configKey);
            if (field == null || field.FieldType != GeneralConfigFieldType.Image)
            {
                return ("Unknown image configuration key.", null);
            }
            if (file == null || file.Length == 0)
            {
                return ("Please select a file to upload.", null);
            }
            if (file.Length > MaxUploadBytes)
            {
                return ("File size exceeds the 5MB limit.", null);
            }

            string ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
            string[] allowed = field.AllowedExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (!allowed.Contains(ext))
            {
                return ($"Unsupported file type. Allowed: {string.Join(", ", allowed)}", null);
            }

            byte[] head = new byte[16];
            int read;
            using (Stream s = file.OpenReadStream())
            {
                read = await s.ReadAsync(head, 0, head.Length);
            }
            if (!LooksLikeImage(ext, head, read))
            {
                return ("The file content does not match an image of type " + ext + ".", null);
            }

            string webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            string targetFolder = Path.Combine(webRoot, "uploads", "branding");
            Directory.CreateDirectory(targetFolder);

            string safeName = $"{field.Key.ToLowerInvariant().Replace('_', '-')}_{DateTime.Now:yyyyMMddHHmmssfff}{ext}";
            string destination = Path.Combine(targetFolder, safeName);
            using (FileStream fs = new FileStream(destination, FileMode.CreateNew))
            {
                await file.CopyToAsync(fs);
            }

            string url = "/uploads/branding/" + safeName;
            string? error = SaveSetting(field.Key, url, userId);
            return error == null ? (null, url) : (error, null);
        }

        private static bool LooksLikeImage(string ext, byte[] b, int n)
        {
            bool StartsWith(params byte[] sig) => n >= sig.Length && sig.Select((x, i) => b[i] == x).All(x => x);

            switch (ext)
            {
                case ".png": return StartsWith(0x89, 0x50, 0x4E, 0x47);
                case ".jpg":
                case ".jpeg": return StartsWith(0xFF, 0xD8, 0xFF);
                case ".gif": return StartsWith(0x47, 0x49, 0x46, 0x38);
                case ".webp": return n >= 12 && StartsWith(0x52, 0x49, 0x46, 0x46) && b[8] == 0x57 && b[9] == 0x45 && b[10] == 0x42 && b[11] == 0x50;
                case ".ico": return StartsWith(0x00, 0x00, 0x01, 0x00);
                case ".svg":
                    string text = System.Text.Encoding.UTF8.GetString(b, 0, n).TrimStart('﻿', ' ', '\r', '\n', '\t');
                    return text.StartsWith("<", StringComparison.Ordinal);
                default: return false;
            }
        }
    }
}
