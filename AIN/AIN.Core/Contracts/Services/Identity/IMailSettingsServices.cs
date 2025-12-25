using AIN.Core.Entities.Identity;

namespace AIN.Core.Contracts.Services.Identity
{
    public interface IMailSettingsServices
    {
       Task SendOtpEmailAsync(Email email);
    }
}
