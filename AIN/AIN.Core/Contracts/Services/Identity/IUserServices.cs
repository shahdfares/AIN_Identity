using AIN.Core.DTOs.Identity;
using AIN.Core.Entities.Identity;

namespace AIN.Core.Contracts.Services.Identity
{
    public interface IUserServices
    {
        Task<AuthResult> SignUpAsync(SignUpDto signUpDto);

        Task<bool> SignUpStepOneAsync(SignUpStepOneDto stepOneDto);
        Task<bool> VerifyOtpAsync(VerifyOtpDto dto);
    }
}
