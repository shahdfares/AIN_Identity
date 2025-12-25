using AIN.Core.Contracts.Services.Attachments;
using AIN.Core.Entities.Attachments;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace AIN.Application.ServicesManager.Attachments
{
    public class AttachmentServices : IAttachmentServices
    {

        private readonly AttachmentSettings _options;

        public AttachmentServices(IOptions<AttachmentSettings> options)
        {
            _options = options.Value;
        }

        public async Task<string?> UploadAsync(IFormFile file, string folderName)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();    // .Name Indicates the Extension's Name not File Name 


            bool isImage = _options.AllowedImageExtensions.Contains(extension);
            bool isVideo = _options.AllowedVideoExtensions.Contains(extension);

            if (!isImage && !isVideo)
                return null;


            if (isImage && file.Length > _options.MaxImageSize)
                return null;

            if (isVideo && file.Length > _options.MaxVideoSize)
                return null;

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\uploads", folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{extension}";            // Must be Unique

            var filePath = Path.Combine(folderPath, fileName);      // File Location Placed

            // Streaming => Data Per Time 

            using var fileStreaming = new FileStream(filePath, FileMode.Create);    // Not Under CLR Controller 

            // using var fileStreaming = File.Create(filePath);            // Both are Correct

            await file.CopyToAsync(fileStreaming);

            return $"uploads/{folderName}/{fileName}";               // For Saving Storage
        }

        public  void Delete(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return;

            // Build full path on the server
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot",
                relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

            // Delete the file if it exists
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
