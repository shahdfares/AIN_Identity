using AIN.Core.DTOs.Identity.profile;
using AIN.Core.Entities.Identity;
using AutoMapper;
using Microsoft.Extensions.Configuration;

namespace AIN.Core.DTOs.Helper
{
    public class ProfilePhotoUrlResolver : IValueResolver<ApplicationUser, ProfileToReturnDto, string>
    {
        private readonly IConfiguration _configuration;

        public ProfilePhotoUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Resolve(ApplicationUser source, ProfileToReturnDto destination, string destMember, ResolutionContext context)
        {

            if (!string.IsNullOrEmpty(source.ProfilePhotoUrl))
                return $"{_configuration["ApiBaseUrl"]}/{source.ProfilePhotoUrl}";

            return string.Empty;
        }
    }
}
