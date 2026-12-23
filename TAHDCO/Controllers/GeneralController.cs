using BAL;
using DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.HPSF;
using Razor.Templating.Core;
using Serilog;
using System.Collections;
using System.Security.Cryptography;
using System.Text;
using Utils;
using Utils.UtilModels;

namespace TAHDCO.Controllers
{
    public class GeneralController : Controller
    {
        private readonly string _ConnectionString;
        private readonly EDPBAL _edpBAL;
        private readonly FTPHelpers _fTPHelpers;
        private FTPModel _fTPModel;
        private readonly string _apiUsername;
        private readonly string _apiPassword;
        public GeneralController(IConfiguration config)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
            _edpBAL = new EDPBAL(config.GetConnectionString("DefaultConnection"), 1);
            _fTPHelpers = new FTPHelpers();
            _fTPModel = new FTPModel();
            _fTPModel.UserName = config["FTP:UserName"]?.ToString() ?? string.Empty;
            _fTPModel.Password = config["FTP:Password"]?.ToString() ?? string.Empty;
            _fTPModel.FtpSite = config["FTP:FtpSite"]?.ToString() ?? string.Empty;
            _apiUsername = config["ApiAuth:Username"] ?? string.Empty;
            _apiPassword = config["ApiAuth:Password"] ?? string.Empty;
        }
        [Authorize]
        public async Task<ActionResult> Index(int id)
        {
            EDPViewModel model = new EDPViewModel();
            if (model.Scheme_GeneralDetails == null)
            {
                model.Scheme_GeneralDetails = new Scheme_DetailsViewModel();
            }
            if (model.MasterDetails == null)
            {
                model.MasterDetails = new Scheme_MasterDetails();
            }
            if (model.Scheme_TradeDetails == null)
            {
                model.Scheme_TradeDetails = new Scheme_TradeViewDetails();
            }
            if (model.Scheme_EDP_CostDetails == null)
            {
                model.Scheme_EDP_CostDetails = new Scheme_EDP_CostViewDetails();
            }
            if (model.Scheme_DocumentDetailList == null)
            {
                model.Scheme_DocumentDetailList = new Scheme_DocumentViewDetails();
            }
            if (model.LPModel == null)
            {
                model.LPModel = new LPViewModel();
            }
            if (model.FTPSModel == null)
            {
                model.FTPSModel = new FTPSViewModel();
            }
            if (model.SHGModel == null)
            {
                model.SHGModel = new SHGViewModel();
            }
            if (model.EDUModel == null)
            {
                model.EDUModel = new EDUViewModel();
            }
            model = _edpBAL.GetEDPDetailsById(id);
            return View(model);
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetApplications(string number = "", string name = "", string status = "")
        {
            try
            {
                int CurrentUserId = Convert.ToInt32(HttpContext.Session.GetString("UserId_en") ?? "0");
                SchemeBAL _schemeBAL = new SchemeBAL(_ConnectionString, CurrentUserId);
                List<ApplicationListModel> applicationList = _schemeBAL.GetApplications(number, name, status);
                return Json(applicationList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                throw;
            }
        }

        // Modified By :  Prithiv RS , Modified Date : 08-07-2025 , Remarks : TNeGA Payment Integration Module
        // Created the PaymentReference model to send data to the external API

        [HttpPost]
        public async Task<IActionResult> Payment_Verify()
        {
            // Basic Auth Check
            string? authHeader = Request.Headers["Authorization"];
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Basic "))
            {
                return Unauthorized(new { Response = new { RESCODE = 401, RESPMSG = "Unauthorized Username" } });
            }

            string decodedUsernamePassword;
            try
            {
                var encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                decodedUsernamePassword = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
            }
            catch (FormatException)
            {
                return Unauthorized(new { Response = new { RESCODE = 401, RESPMSG = "Invalid Authorization Header Format" } });
            }

            var split = decodedUsernamePassword.Split(':');

            if (split.Length != 2)
            {
                return Unauthorized(new { Response = new { RESCODE = 401, RESPMSG = "Invalid Authorization Header Format" } });
            }

            var username = split[0];
            var password = split[1];

            if (username != _apiUsername || password != _apiPassword)
            {
                return Unauthorized(new { Response = new { RESCODE = 401, RESPMSG = "Unauthorized Username" } });
            }

            // Read raw JSON body
            string body;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                body = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                return BadRequest(new { Response = new { RESCODE = 400, RESPMSG = "Request body is required" } });
            }

            esevairefModel? model;
            try
            {
                // Extract "Request" part
                var json = JObject.Parse(body);
                var requestJson = json["Request"]?.ToString();
                if (string.IsNullOrEmpty(requestJson))
                {
                    return BadRequest(new { Response = new { RESCODE = 400, RESPMSG = "Invalid Request Format" } });
                }

                // Deserialize into existing esevairefModel
                model = JsonConvert.DeserializeObject<esevairefModel>(requestJson);
            }
            catch (JsonException)
            {
                return BadRequest(new { Response = new { RESCODE = 400, RESPMSG = "Invalid JSON Request Format" } });
            }

            if (model == null)
            {
                return BadRequest(new { Response = new { RESCODE = 400, RESPMSG = "Invalid Request Format" } });
            }

            // Process
            var response = _edpBAL.ProcessPayment(model);

            return Ok(new { Response = response });
        }



        [HttpPost]
        [AllowAnonymous]
        [Route("General/GenerateChecksum")]
        [Consumes("application/json")]
        public IActionResult GenerateChecksum([FromBody] ChecksumRequest model)
        {
            if (model == null || string.IsNullOrEmpty(model.Data) || string.IsNullOrEmpty(model.Value))
                return BadRequest(new { status = "error", message = "Invalid input" });

            var checksum = SignData(model.Data, model.Value);
            return Ok(new { status = "success", checksum });
        }

        public class ChecksumRequest
        {
            public string Data { get; set; }
            public string Value { get; set; }
        }

        public string SignData(string data, string secretAccessKey)
        {
            byte[] secretKey = Encoding.UTF8.GetBytes(secretAccessKey);
            using (var hmac = new HMACSHA512(secretKey))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                byte[] rawHmac = hmac.ComputeHash(bytes);
                return Convert.ToBase64String(rawHmac);
            }
        }


    }


}
