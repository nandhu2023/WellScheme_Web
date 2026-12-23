using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BAL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Model;
using Serilog;
using TAHDCO.SessionExtensions;

namespace TAHDCO.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public AuthController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [HttpGet]
        [Route("auth/callback")]
        public async Task<IActionResult> SSOCallback(string token, string username)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMsg"] = "SSO token missing.";
                    return RedirectToAction("Index", "Login");
                }

                // STEP 1: Verify token with ADTW
                var client = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Post, _config["ADTWSSo:VerifyTokenUrl"]);
                request.Headers.Add("x-api-key", _config["ADTWSSo:ApiKey"]);
                request.Content = new StringContent(
                    JsonSerializer.Serialize(new { token = token }), Encoding.UTF8, "application/json");

                var adtwResponse = await client.SendAsync(request);

                var adtwBody = await adtwResponse.Content.ReadAsStringAsync();
                Log.Information("ADTW Verify: {Status} | {Body}", (int)adtwResponse.StatusCode, adtwBody);

                if (!adtwResponse.IsSuccessStatusCode)
                {
                    TempData["ErrorMsg"] = "SSO verification failed.";
                    return RedirectToAction("Index", "Login");
                }

                var adtwResult = JsonSerializer.Deserialize<ADTWVerifyResponse>(adtwBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (adtwResult == null || !adtwResult.Valid)
                {
                    TempData["ErrorMsg"] = "Invalid or expired SSO token.";
                    return RedirectToAction("Index", "Login");
                }

                // STEP 2: Check portal access
                bool hasAccess = adtwResult.Data?.Portals?
                    .Any(p => p.PortalName == _config["ADTWSSo:SourcePortal"]) ?? false;

                if (!hasAccess)
                {
                    TempData["ErrorMsg"] = "You do not have access to this portal.";
                    return RedirectToAction("Index", "Login");
                }

                // STEP 3: Get email from ADTW response
                string email = adtwResult.Data?.Email ?? username;
                Log.Information("ADTW SSO Login attempt for email: {Email}", email);

                var connectionString = _config.GetConnectionString("DefaultConnection");
                LoginBAL _loginBAL = new LoginBAL(connectionString);
                UserBAL _userBAL = new UserBAL(connectionString, 0);

                // STEP 4: Find user by email in DB
                UserModel localUser = _userBAL.GetUserByEmail(email);
                int userId = 0;

                if (localUser != null && localUser.Id > 0)
                {
                    // Email matched — use this user
                    userId = localUser.Id;
                    Log.Information("ADTW SSO: Email matched. UserId={UserId}", userId);
                }
                else
                {
                    // Email not found — fallback to Super Admin
                    UserModel adminUser = _userBAL.GetSuperAdminUser();
                    if (adminUser == null || adminUser.Id == 0)
                    {
                        TempData["ErrorMsg"] = "No matching user found. Contact admin.";
                        return RedirectToAction("Index", "Login");
                    }
                    userId = adminUser.Id;
                    Log.Warning("ADTW SSO: Email {Email} not found. Falling back to SuperAdmin UserId={AdminId}", email, userId);
                }

                // STEP 5: Use SAME SetLogin pattern as LoginController
                UserPrivillageInfoModel userDetails = _loginBAL.GetUserPrivillageInfo(userId);
                userDetails.UserName = email;
                userDetails.Password = "";

                await SetSSOLogin(userDetails, email);

                return RedirectToAction("Applications", "User");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ADTW SSO Error: {Message}", ex.Message);
                TempData["ErrorMsg"] = "An error occurred during SSO login.";
                return RedirectToAction("Index", "Login");
            }
        }

        // ── Same as LoginController.SetLogin — but for SSO ──────────
        private async Task SetSSOLogin(UserPrivillageInfoModel model, string email)
        {
            HttpContext.Session.Clear();
            HttpContext.Session.SetString("UserName", email);
            HttpContext.Session.SetString("UserId_en", model.UserId.ToString());
            HttpContext.Session.SetString("LoginType", "USER");
            HttpContext.Session.SetObject("CurrentUser", model);   // ← This is critical

            ClaimsIdentity identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.Role, "USER")
            }, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }

    // ── ADTW Response Models ─────────────────────────────────────────
    public class ADTWVerifyResponse
    {
        [JsonPropertyName("success")] public bool Success { get; set; }
        [JsonPropertyName("valid")] public bool Valid { get; set; }
        [JsonPropertyName("data")] public ADTWUserData Data { get; set; }
    }

    public class ADTWUserData
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("email")] public string Email { get; set; }
        [JsonPropertyName("username")] public string Username { get; set; }
        [JsonPropertyName("phone_number")] public string PhoneNumber { get; set; }
        [JsonPropertyName("is_superadmin")] public bool IsSuperAdmin { get; set; }
        [JsonPropertyName("portals")] public List<ADTWPortal> Portals { get; set; }
        [JsonPropertyName("expires_at")] public DateTime? ExpiresAt { get; set; }
    }

    public class ADTWPortal
    {
        [JsonPropertyName("portal_id")] public int PortalId { get; set; }
        [JsonPropertyName("portal_name")] public string PortalName { get; set; }
        [JsonPropertyName("role_type")] public string RoleType { get; set; }
    }
}