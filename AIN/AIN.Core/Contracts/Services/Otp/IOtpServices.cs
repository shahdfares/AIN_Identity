using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Contracts.Services.Otp
{
    public interface IOtpServices
    {
        Task<string> GenerateAndSendOtpAsync(string email, string userName);

        Task<bool> VerifyOtpAsync(string email, string otp);
    }
}
