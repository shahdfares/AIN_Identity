using AIN.Core.DTOs.Identity.profile;
using AIN.Core.Entities.Identity;

namespace AIN.Core.Contracts.Services.Identity.Profile
{
    public interface IProfileServices
    {
        Task<ProfileToReturnDto> GetMyProfile(string? userId);
        Task<AuthResult> UpdateProfileAsync(string? userId, UpdateProfileDto updateProfileDto);
    }
}
