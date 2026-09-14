namespace azure_ocr_api.src.Analysis_Document.Services
{
    public interface IMinioService
    {
        Task<string> UploadStreamFileAsync( string objectName, Stream stream);
        Task<string> GetFileAsync(string objectName);
        Task RemoveFileAsync(string objectName);
        Task<string> UploadFileAsync( string objectName, IFormFile file);
    }
}