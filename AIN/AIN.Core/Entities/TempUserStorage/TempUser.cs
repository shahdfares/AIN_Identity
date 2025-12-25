using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.TempUserStorage
{
    public class TempUser
    {
        public required string DisplayName { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required string SSN { get; set; }

        public bool EmailVerified { get; set; } = false;
        public string? IDCardFrontUrl { get; set; }
        public string? IDCardBackUrl { get; set; }
        public string? ProfilePhotoUrl { get; set; }
    }
}
