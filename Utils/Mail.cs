using System.Collections.Immutable;
using System.Net;
using System.Net.Mail;
using Serilog;
using Utils.Interface;

namespace Utils
{
    public static class Mail
    {

        public static bool _SSL;
        public static string _Email;
        public static string _Password;
        public static string _From;
        public static string _SmtpServer;
        public static int _Port;


        public static bool SendMail(IMailConfig config, IDictionary<string, MemoryStream> attachemnts = null)
        {
            if (config == null || string.IsNullOrWhiteSpace(_SmtpServer) || string.IsNullOrWhiteSpace(_From) || _Port <= 0)
            {
                return false;
            }

            using (SmtpClient client = new SmtpClient(_SmtpServer, _Port))
            {
                MailMessage mailMessage = new MailMessage();
                try
                {
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.EnableSsl = _SSL;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(_Email, _Password);
                    client.Timeout = 10000;

                    mailMessage.From = new MailAddress(_From);

                    if (attachemnts != null)
                    {
                        foreach (var attachemnt in attachemnts)
                        {
                            mailMessage.Attachments.Add(new Attachment(attachemnt.Value, attachemnt.Key));
                        }
                    }
                    foreach (var address in config.To ?? Array.Empty<string>())
                    {
                        if (!string.IsNullOrWhiteSpace(address))
                        {
                            mailMessage.To.Add(address.Trim());
                        }
                    }
                    if (mailMessage.To.Count == 0)
                    {
                        return false;
                    }
                    foreach (var address in config.CC ?? Array.Empty<string>())
                    {
                        if (!string.IsNullOrWhiteSpace(address))
                        {
                            mailMessage.CC.Add(address.Trim());
                        }
                    }
                    foreach (var address in config.BCC ?? Array.Empty<string>())
                    {
                        if (!string.IsNullOrWhiteSpace(address))
                        {
                            mailMessage.Bcc.Add(address.Trim());
                        }
                    }
                    config.Body = config.Body ?? string.Empty;
                    config.Subject = config.Subject ?? string.Empty;
                    foreach (var dict in config.BodyPlaceHolders ?? ImmutableDictionary<string, string>.Empty)
                    {
                        config.Body = config.Body.Replace(dict.Key, dict.Value ?? string.Empty);
                    }
                    foreach (var dict in config.SubjectPlaceHolders ?? ImmutableDictionary<string, string>.Empty)
                    {
                        config.Subject = config.Subject.Replace(dict.Key, dict.Value ?? string.Empty);
                    }

                    mailMessage.Body = config.Body;
                    mailMessage.Subject = config.Subject;
                    client.Send(mailMessage);

                    return true;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "SendMail failed: {Message}", ex.Message);
                    return false;
                }
                finally
                {
                    if (mailMessage != null)
                    {
                        ((IDisposable)mailMessage).Dispose();
                    }
                }
            }
        }

        public static void SendMailAsync(IMailConfig config, IDictionary<string, MemoryStream> attachemnts = null)
        {
            if (config == null || string.IsNullOrWhiteSpace(_SmtpServer) || string.IsNullOrWhiteSpace(_From) || _Port <= 0)
            {
                return;
            }

            SmtpClient client = new SmtpClient(_SmtpServer, _Port);
            MailMessage mailMessage = new MailMessage();
            try
            {
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.EnableSsl = _SSL;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_Email, _Password);
                client.Timeout = 10000;
                mailMessage.From = new MailAddress(_From);
                if (attachemnts != null)
                {
                    foreach (var attachemnt in attachemnts)
                    {
                        mailMessage.Attachments.Add(new Attachment(attachemnt.Value, attachemnt.Key));
                    }
                }
                foreach (var address in config.To ?? Array.Empty<string>())
                {
                    if (!string.IsNullOrWhiteSpace(address))
                    {
                        mailMessage.To.Add(address.Trim());
                    }
                }
                if (mailMessage.To.Count == 0)
                {
                    mailMessage.Dispose();
                    client.Dispose();
                    return;
                }
                foreach (var address in config.CC ?? Array.Empty<string>())
                {
                    if (!string.IsNullOrWhiteSpace(address))
                    {
                        mailMessage.CC.Add(address.Trim());
                    }
                }
                foreach (var address in config.BCC ?? Array.Empty<string>())
                {
                    if (!string.IsNullOrWhiteSpace(address))
                    {
                        mailMessage.Bcc.Add(address.Trim());
                    }
                }
                config.Body = config.Body ?? string.Empty;
                config.Subject = config.Subject ?? string.Empty;
                foreach (var dict in config.BodyPlaceHolders ?? ImmutableDictionary<string, string>.Empty)
                {
                    config.Body = config.Body.Replace(dict.Key, dict.Value ?? string.Empty);
                }
                foreach (var dict in config.SubjectPlaceHolders ?? ImmutableDictionary<string, string>.Empty)
                {
                    config.Subject = config.Subject.Replace(dict.Key, dict.Value ?? string.Empty);
                }

                mailMessage.Body = config.Body;
                mailMessage.Subject = config.Subject;
                mailMessage.IsBodyHtml = config.IsBodyHtml;
                client.SendCompleted += new SendCompletedEventHandler(SendCompleted);
                client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "SendMailAsync failed: {Message}", ex.Message);
                mailMessage.Dispose();
                client.Dispose();
            }
        }

        private static void SendCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                //"user Send canceled."
            }
            if (e.Error != null)
            {
                //"Send error."
            }
            else
            {
                //"Send success."
            }

            SmtpClient client = (SmtpClient)sender;
            client.Dispose();
        }
    }
}
