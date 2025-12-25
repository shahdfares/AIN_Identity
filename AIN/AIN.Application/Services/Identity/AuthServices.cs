using AIN.Core.Contracts.Services.Identity;
using AIN.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AIN.Application.Services.Identity
{
    public class AuthServices : IAuthServices
    {
        private readonly IConfiguration _configuration;

        public AuthServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> CreateTokenAsync(ApplicationUser user, UserManager<ApplicationUser> userManager)
        {
            // Private Claims (User-Defined)
            var authClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.GivenName,user.UserName!),
                new Claim(ClaimTypes.Email,user.Email!)

            };

            // Get User Role
            var UserRole = await userManager.GetRolesAsync(user);

            foreach (var role in UserRole)
                authClaims.Add(new Claim(ClaimTypes.Role, role));

            var key = _configuration["JWT:SecurityKey"];
            if (string.IsNullOrEmpty(key))
                throw new Exception("JWT SecurityKey is not configured!");

            var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));


            // Create Token Object 
            var token = new JwtSecurityToken(
                // Register Claims
                issuer: _configuration["JWT:issuer"],
                audience: _configuration["JWT:audience"],
                expires: DateTime.UtcNow.AddDays(double.Parse(_configuration["JWT:ExpireTime"]!)),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authKey, SecurityAlgorithms.HmacSha256Signature)
                );

            // Create Token
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
  
}
