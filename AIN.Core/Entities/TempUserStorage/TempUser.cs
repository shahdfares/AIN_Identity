using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Entities.TempUserStorage
{
    public class TempUser
    {
        public string DisplayName { get; set; } = default!;
        public  string UserName { get; set; }  = default!;
        public  string Password { get; set; }  = default!;
        public  string Email { get; set; } = default!;
        public  string PhoneNumber { get; set; } = default!;
        public  string SSN { get; set; } = default!;

        public bool EmailVerified { get; set; } 
        public string? IDCardFrontUrl { get; set; }
        public string? IDCardBackUrl { get; set; }
        public string? ProfilePhotoUrl { get; set; }
    }
}
