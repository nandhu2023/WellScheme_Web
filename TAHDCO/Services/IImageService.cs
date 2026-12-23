namespace TAHDCO.Services
{
    public interface IImageService
    {
        public string GetImage(string Id);
        public Task<byte[]> GetImageByte(string Id);
    }
}
