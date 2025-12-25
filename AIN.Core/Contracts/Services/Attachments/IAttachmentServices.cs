using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AIN.Core.Contracts.Services.Attachments
{
    public interface IAttachmentServices
    {
        Task<string?> UploadAsync(IFormFile file, string folderName);
         void Delete(string? relativePath);
    }
}
