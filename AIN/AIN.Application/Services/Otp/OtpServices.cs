using AIN.Core.Contracts.Services.Identity;
using AIN.Core.Contracts.Services.Otp;
using AIN.Core.Entities.Identity;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text;

namespace AIN.Application.Services.Otp
{
    public class OtpServices : IOtpServices
    {
        private readonly IMailSettingsServices _mailServices;
        private IDatabase _database;
        private const int MaxAttempts = 5;

        public OtpServices(IMailSettingsServices mailServices, IConnectionMultiplexer redid)
        {
            _mailServices = mailServices;
            _database = redid.GetDatabase();
        }
        public async Task<string> GenerateAndSendOtpAsync(string email, string userName)
        {
            await CheckOtpRateLimitAsync(email);
          
            var otp = new Random().Next(100000, 999999).ToString();

            var hashedOtp = HashOtp(otp);

            // store hashed OTP with 3 minutes expiry
            await _database.StringSetAsync($"otp:{email}", hashedOtp, TimeSpan.FromMinutes(3));

            var mail = BuildOtpEmail(email, otp, userName);   

            await _mailServices.SendOtpEmailAsync(mail);

            return otp;
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            // Check max attempts before validating OTP
            await CheckOtpAttempts(email);

            var key = $"otp:{email}";

            // Get the stored storedHashedOtp from Redis
            var storedHashedOtp = await _database.StringGetAsync($"otp:{key}");

            // Return false if storedHashedOtp is invalid
            if (storedHashedOtp != otp)
                return false;

            // storedHashedOtp is valid → remove it and attempts counter
            await _database.KeyDeleteAsync(key);
            await _database.KeyDeleteAsync($"otp:attempts:{email}");

            return true;
        }

        private async Task CheckOtpRateLimitAsync(string email)
        {
            var key = $"otp:rate:{email}";

            // If key exists → user requested OTP recently → throw exception
            if (await _database.KeyExistsAsync(key))
                throw new Exception("Please wait 60 seconds before requesting another OTP.");

            // Lock for 60 seconds, Set a temporary key in Redis to prevent multiple OTP requests within 60 seconds
            await _database.StringSetAsync(key, "1", TimeSpan.FromSeconds(60));
        }

        private Email BuildOtpEmail(string to, string userName, string otp)
        {
            return new Email
            {
                To = to,
                Subject = $"Hello {userName}, your OTP code",
                Body = $"Hi {userName}, your OTP is <b>{otp}</b>."
            };
        }
        private async Task CheckOtpAttempts(string email)
        {
            var key = $"otp:attempts:{email}";
            var attempts = await _database.StringIncrementAsync(key);

            if (attempts == 1)
                await _database.KeyExpireAsync(key, TimeSpan.FromMinutes(3));

            if (attempts > MaxAttempts)
                throw new Exception("Too many attempts. Please request a new OTP.");
        }

        private static string HashOtp(string input)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hashBytes);
        }

    }
}
