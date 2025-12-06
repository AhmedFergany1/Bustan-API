using Bustan.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Http;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class FileService : IFileService
    {
        public FileService()
        {
            
        }
        public async Task<string> UploadFileAsync(
            IFormFile file, string folderName)
        {
            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "uploads", folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folderName}/{fileName}";
        }

        public void DeleteFileUrl(string fileUrl)
        {
            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", 
                fileUrl.TrimStart('/'));

            if (File.Exists(folderPath))
                File.Delete(folderPath);
        }

        public async Task<string> UpdateFileAsync(IFormFile file, 
            string folderName, string existingFileUrl)
        {
            if (!string.IsNullOrEmpty(existingFileUrl))
            {
                DeleteFileUrl(existingFileUrl);
            }
            return await UploadFileAsync(file, folderName);
        }
    }
}
