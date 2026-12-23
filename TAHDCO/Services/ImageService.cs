using NPOI.HPSF;
using Utils;

namespace TAHDCO.Services
{
    public class ImageService : IImageService
    {
        private FTPModel _fTPModel;
        private readonly FTPHelpers _fTPHelpers;
        public ImageService(IConfiguration config)
        {
            _fTPModel = new FTPModel();
            _fTPModel.UserName = config["FTP:UserName"].ToString();
            _fTPModel.Password = config["FTP:Password"].ToString();
            _fTPModel.FtpSite = config["FTP:FtpSite"].ToString();

            _fTPHelpers = new FTPHelpers();
        }
        public string GetImage(string fileName)
        {
            if (!string.IsNullOrEmpty(fileName))
            {
                _fTPModel.FileName = fileName;
                string fileContent = _fTPHelpers.DownloadFile(_fTPModel);
                return fileContent;
            }

            return null;
        }
        public Task<byte[]> GetImageByte(string fileName)
        {
            if (!string.IsNullOrEmpty(fileName))
            {
                _fTPModel.FileName = fileName;
                return _fTPHelpers.GetFileByteAsync(_fTPModel);
            }
            return null;
        }
    }
}
