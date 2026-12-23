using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Utilities;
using Serilog;
using System.Net;

namespace Utils
{
    public class FTPModel
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FtpSite { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FolderName { get; set; } = string.Empty;
        public string FileFromBase64 { get; set; } = string.Empty;
        public IFormFile? file { get; set; } = null;
    }
    public class FTPHelpers
    {
        public bool UploadFile(FTPModel fTP)
        {
            try
            {
                // Build correct FTP URL
                // Your FTP user already lands in h:\root\home\pixous002-001\www\tncwwb-qa\ftp
                // So just append the filename (or subfolder + filename)
                string urlString = fTP.FtpSite + "/" + fTP.FileName;
                Uri uri = new Uri(urlString);

                // Create request
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);

                // Recommended settings
                request.UsePassive = true;
                request.UseBinary = true;
                request.KeepAlive = false;

                // Copy file content
                byte[] fileContents;
                using (var ms = new MemoryStream())
                {
                    fTP?.file?.CopyTo(ms);
                    fileContents = ms.ToArray();
                }

                request.ContentLength = fileContents.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileContents, 0, fileContents.Length);
                }

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    // Correct success check
                    return response.StatusCode == FtpStatusCode.ClosingData;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return false;
            }
        }

        public bool MakeDirectory(FTPModel fTP)
        {
            try
            {
                bool result;
                Uri uri = new Uri(fTP.FtpSite + "/" + fTP.FolderName);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    result = response.StatusCode == FtpStatusCode.CommandOK ? true : false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return true;
            }
        }
        public string DownloadFile(FTPModel fTP)
        {
            try
            {
                string base64;
                Uri uri = new Uri(fTP.FtpSite + "/" + fTP.FileName);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    Stream responseStream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(responseStream);
                    byte[] bytes;
                    using (var memoryStream = new MemoryStream())
                    {
                        responseStream.CopyTo(memoryStream);
                        bytes = memoryStream.ToArray();
                    }
                    base64 = Convert.ToBase64String(bytes);
                    reader.Close();
                    responseStream.Close();
                }
                return base64;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return "";
            }
        }
        public async Task<byte[]> GetFile(FTPModel fTP)
        {
            try
            {
                Uri uri = new Uri(fTP.FtpSite + "/" + fTP.FileName);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);
                byte[] bytes;
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    Stream responseStream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(responseStream);
                    using (var memoryStream = new MemoryStream())
                    {
                        responseStream.CopyTo(memoryStream);
                        bytes = memoryStream.ToArray();
                    }
                    reader.Close();
                    responseStream.Close();
                }
                return bytes;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return null;
            }
        }
        public async Task<byte[]> GetFileByteAsync(FTPModel fTP)
        {
            try
            {
                Uri uri = new Uri(fTP.FtpSite + "/" + fTP.FileName);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);
                byte[] bytes;
                using (FtpWebResponse response = (FtpWebResponse) await request.GetResponseAsync())
                {
                    Stream responseStream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(responseStream);
                    using (var memoryStream = new MemoryStream())
                    {
                        await responseStream.CopyToAsync(memoryStream);
                        bytes = memoryStream.ToArray();
                    }
                    reader.Close();
                    responseStream.Close();
                }
                return bytes;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return null;
            }
        }
        public bool UploadFileFromBase64(FTPModel fTP)
        {
            try
            {
                bool result;
                Uri uri = new Uri(fTP.FtpSite + "/" + fTP.FileName);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);
                byte[] fileContents = Convert.FromBase64String(fTP.FileFromBase64);
                request.ContentLength = fileContents.Length;
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileContents, 0, fileContents.Length);
                }
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    result = response.StatusCode == FtpStatusCode.CommandOK ? true : false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return false;
            }
        }

        public bool DeleteFile(FTPModel fTP)
        {
            try
            {
                Uri uri = new Uri(fTP.FtpSite + "/" + fTP.FileName);
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = WebRequestMethods.Ftp.DeleteFile;
                request.Credentials = new NetworkCredential(fTP.UserName, fTP.Password);

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();

                if (response.StatusDescription.Contains("250 DELE command successful."))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
}
