using Model;
using Serilog;

namespace Utils
{
    public static class SMSFunctions
    {
        public static bool SentSMS(SMSConfiguration _confg, List<string> mobileNumbers, string Message)
        {
            if (_confg == null || mobileNumbers == null || mobileNumbers.Count == 0 || string.IsNullOrEmpty(Message) || string.IsNullOrEmpty(_confg.RequestURL))
            {
                return false;
            }

            try
            {
                using HttpClient _httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(15)
                };

                string QString = "?";

                QString += "user=" + Uri.EscapeDataString(_confg.UserName ?? string.Empty);
                QString += "&password=" + Uri.EscapeDataString(_confg.Password ?? string.Empty);
                QString += "&senderid=" + Uri.EscapeDataString(_confg.senderid ?? string.Empty);
                QString += "&channel=" + Uri.EscapeDataString(_confg.channel ?? string.Empty);
                QString += "&DCS=" + Uri.EscapeDataString(_confg.DCS.ToString());
                QString += "&flashsms=" + Uri.EscapeDataString(_confg.flashsms.ToString());
                QString += "&number=" + Uri.EscapeDataString(string.Join(",", mobileNumbers));
                QString += "&text=" + Uri.EscapeDataString(Message);
                QString += "&route=" + Uri.EscapeDataString(_confg.route.ToString());

                HttpResponseMessage message = _httpClient.GetAsync(_confg.RequestURL + QString).GetAwaiter().GetResult();

                if (message.StatusCode == System.Net.HttpStatusCode.Forbidden || message.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return false;
                }
                else if (message.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "SMS send failed for numbers {MobileNumbers}: {Message}", string.Join(",", mobileNumbers), ex.Message);
            }

            return false;
        }
    }
}
