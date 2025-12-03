

using Microsoft.AspNetCore.Http;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folderName);
        void DeleteFileUrl(string fileUrl);
        Task<string> UpdateFileAsync(IFormFile file, string folderName, string existingFileUrl);
    }
}
