using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.Attachments
{
    public class AttachmentSettings
    {
        public long MaxImageSize { get; set; }
        public long MaxVideoSize { get; set; }
        public List<string> AllowedImageExtensions { get; set; } = [];
        public List<string> AllowedVideoExtensions { get; set; } = [];
      

    }
}
