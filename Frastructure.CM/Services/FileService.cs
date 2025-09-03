using Domain.CM.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Frastructure.CM.Services
{
    public class FileService : IFileService
    {
        private readonly IConfiguration _configuration;
        private readonly string _uploadPath;

        public FileService(IConfiguration configuration)
        {
            _configuration = configuration;
            _uploadPath = _configuration["FileStorage:UploadPath"] ?? "wwwroot/uploads";
            
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(_uploadPath, uniqueFileName);

            using (var fileStream2 = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fileStream2);
            }

            return $"/uploads/{uniqueFileName}";
        }

        public async Task<Stream> DownloadFileAsync(string fileUrl)
        {
            var filePath = Path.Combine(_uploadPath, Path.GetFileName(fileUrl));
            
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found", filePath);
            }

            return new FileStream(filePath, FileMode.Open, FileAccess.Read);
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            var filePath = Path.Combine(_uploadPath, Path.GetFileName(fileUrl));
            
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public bool IsValidFileType(string fileName, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        public bool IsValidFileSize(long fileSize, long maxSizeInBytes)
        {
            return fileSize <= maxSizeInBytes;
        }
    }
}
