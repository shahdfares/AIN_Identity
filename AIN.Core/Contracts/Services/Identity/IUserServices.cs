using AIN.Core.DTOs.Identity;
using AIN.Core.Entities.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace AIN.Core.Contracts.Services.Identity
{
    public interface IUserServices
    {
        Task<AuthResult> SignUpStepOneAsync(SignUpStepOneDto stepOneDto);
        Task<AuthResult> VerifyOtpAsync(VerifyOtpDto dto);
        Task<AuthResult> UploadIdCardsAsync (string email, IFormFile frontFile, IFormFile backFile);
        Task<AuthResult> UploadProfilePhotoAsync(string email, IFormFile photoFile);
        Task<AuthResult> CompleteSignUpAsync(string email);
        Task<AuthResult> LogInAsync(LoginDto loginDto);
        Task SignOutAsync(string token);
        Task SendResetPasswordUrlEmailAsync(ForgotPasswordDto forgotPasswordDto, string scheme, string host);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);

    }
}
