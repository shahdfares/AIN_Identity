using AIN.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Contracts.Services.Identity
{
    public interface IAuthServices
    {
        Task<(string AccessToken, string RefreshToken)> CreateTokenAsync(ApplicationUser user, UserManager<ApplicationUser> userManager);
    }
}
