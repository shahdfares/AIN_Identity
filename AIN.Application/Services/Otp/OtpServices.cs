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

        private const int OtpExpiryMinutes = 10;
        private const int RateLimitSeconds = 60;
        private const int MaxAttempts = 5;

        public OtpServices(IMailSettingsServices mailServices, IConnectionMultiplexer redid)
        {
            _mailServices = mailServices;
            _database = redid.GetDatabase();
        }
        public async Task<string> GenerateAndSendOtpAsync(string email, string userName)
        {
            await CheckOtpRateLimitAsync(email);

            var key = $"otp:{email}";
            var existingOtp = await _database.StringGetAsync(key);

            string otp;

            if (!string.IsNullOrEmpty(existingOtp))
            {
                
                otp = existingOtp!;
            }

            else
            {
                otp = new Random().Next(100000, 999999).ToString();

                var hashedOtp = HashOtp(otp);

                // store hashed OTP with 3 minutes expiry
                await _database.StringSetAsync($"otp:{email}", hashedOtp, TimeSpan.FromMinutes(OtpExpiryMinutes));
            }

            var mail = BuildOtpEmail(email, userName, otp);   

            await _mailServices.SendEmailAsync(mail);

            return otp;
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            // Check max attempts
            await CheckOtpAttemptsAsync(email);

            var key = $"otp:{email}";

            var storedHashedOtp = await _database.StringGetAsync(key);

            if (string.IsNullOrEmpty(storedHashedOtp) || storedHashedOtp != HashOtp(otp))
                return false;

            // OTP is correct → delete OTP and attempts counter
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
            await _database.StringSetAsync(key, "1", TimeSpan.FromSeconds(RateLimitSeconds));
        }

        private Email BuildOtpEmail(string to, string userName, string otp)
        {
            return new Email
            {
                To = to,
                Subject = $"Hello, {userName}, your OTP code",
                Body = $"Hi, {userName}, your OTP is <b>{otp}</b>."
            };
        }
        private async Task CheckOtpAttemptsAsync(string email)
        {
            var attemptsKey = $"otp:attempts:{email}";

            // Get current attempts count
            var attemptsValue = await _database.StringGetAsync(attemptsKey);

            // If attempts reached the maximum limit → block verification
            if (attemptsValue.HasValue && int.Parse(attemptsValue!) >= MaxAttempts)
                throw new Exception("Maximum OTP attempts reached. Please request a new OTP.");

            // Increment attempts count
            await _database.StringIncrementAsync(attemptsKey);

            // Ensure attempts expire with OTP expiration time
            await _database.KeyExpireAsync(
                attemptsKey,
                TimeSpan.FromMinutes(OtpExpiryMinutes));
        }

        private static string HashOtp(string otp)
        {
            using var sha256 = SHA256.Create();
            
            var bytes = Encoding.UTF8.GetBytes(otp);
            
            var hash = sha256.ComputeHash(bytes);
           
            return Convert.ToBase64String(hash);
        }

    }
}
