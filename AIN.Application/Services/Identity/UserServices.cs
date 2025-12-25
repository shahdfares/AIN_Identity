using AIN.Core.Contracts.Services.Attachments;
using AIN.Core.Contracts.Services.Identity;
using AIN.Core.Contracts.Services.Otp;
using AIN.Core.Contracts.Services.TempUserStorage;
using AIN.Core.DTOs.Identity;
using AIN.Core.Entities.Identity;
using AIN.Core.Entities.TempUserStorage;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace AIN.Application.Services.Identity
{
    public class UserServices : IUserServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITempUserServices _tempUserServices;
        private readonly IOtpServices _otpServices;
        private readonly IAttachmentServices _attachmentServices;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IMailSettingsServices _mailSettingsServices;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IDatabase _database;

        public UserServices(UserManager<ApplicationUser> userManager,
            ITempUserServices tempUserServices,
            IOtpServices otpServices,
            IAttachmentServices attachmentServices,
            IMapper mapper,
            IAuthServices authServices,
            IMailSettingsServices mailSettingsServices,
            SignInManager<ApplicationUser> signInManager,
            IConnectionMultiplexer redis)
        {
            _userManager = userManager;
            _tempUserServices = tempUserServices;
            _otpServices = otpServices;
            _attachmentServices = attachmentServices;
            _mapper = mapper;
            _authServices = authServices;
            _mailSettingsServices = mailSettingsServices;
            _signInManager = signInManager;
            _database = redis.GetDatabase();
        }

       
        #region Sign Up

        // Step One
        public async Task<AuthResult> SignUpStepOneAsync(SignUpStepOneDto stepOneDto)
        {
            var validationResult = await ValidateSignUpAsync(stepOneDto);

            if (!validationResult.IsSuccess)
                return validationResult;

            var tempUser = _mapper.Map<TempUser>(stepOneDto);

            tempUser.EmailVerified = false;

            await _tempUserServices.SaveTempUserAsync(tempUser);

            await _otpServices.GenerateAndSendOtpAsync(stepOneDto.Email, stepOneDto.UserName);

            return AuthResult.Success(message: "OTP Sent Successfully");

        }

        // Step Two
        public async Task<AuthResult> VerifyOtpAsync(VerifyOtpDto dto)
        {
            if (!await _otpServices.VerifyOtpAsync(dto.Email, dto.OtpCode))
                return AuthResult.Fail(message: "Invalid OTP");

            var tempUser = await _tempUserServices.GetTempUserAsync(dto.Email);

            if (tempUser is null)
                return AuthResult.Fail(message: "Session Expired");

            tempUser.EmailVerified = true;

            await _tempUserServices.SaveTempUserAsync(tempUser);

            return AuthResult.Success();
        }

        // Step Three 
        public async Task<AuthResult> UploadIdCardsAsync(string email, IFormFile frontFile, IFormFile backFile)
        {

            var tempUser = await _tempUserServices.GetTempUserAsync(email);

            if (tempUser == null)
                return AuthResult.Fail(message: "Temp user not found");

            var frontUrl = await _attachmentServices.UploadAsync(frontFile, "IdCards");
            var backUrl = await _attachmentServices.UploadAsync(backFile, "IdCards");

            if (frontUrl == null || backUrl == null)
                return AuthResult.Fail(message: "Upload failed");

            tempUser.IDCardFrontUrl = frontUrl;
            tempUser.IDCardBackUrl = backUrl;

            await _tempUserServices.SaveTempUserAsync(tempUser);

            return AuthResult.Success();
        }

        // Step Four
        public async Task<AuthResult> UploadProfilePhotoAsync(string email, IFormFile photoFile)
        {
            var tempUser = await _tempUserServices.GetTempUserAsync(email);

            if (tempUser == null) return AuthResult.Fail(message: "Temp user not found");

            var profileUrl = await _attachmentServices.UploadAsync(photoFile, "UserPhotos");

            if (profileUrl == null)
                return AuthResult.Fail(message: "Profile upload failed");

            tempUser.ProfilePhotoUrl = profileUrl;

            await _tempUserServices.SaveTempUserAsync(tempUser);

            return AuthResult.Success();
        }

        // Step Five
        public async Task<AuthResult> CompleteSignUpAsync(string email)
        {
            var tempUser = await _tempUserServices.GetTempUserAsync(email);

            if (tempUser is null)
                return AuthResult.Fail(message: "Temporary user not found");

            var user = _mapper.Map<ApplicationUser>(tempUser);

            user.EmailConfirmed = true;
            user.TrustPoints = 0;
            user.Badge = Core.Entities.Enums.TrustBadge.Newcomer;

            var result = await _userManager.CreateAsync(user, tempUser.Password);

            if (!result.Succeeded)
                return AuthResult.Fail(errors: result.Errors.ToDictionary(e => e.Code, e => e.Description));

            var (accessToken, refreshToken) = await _authServices.CreateTokenAsync(user, _userManager);

            await _tempUserServices.DeleteTempUserAsync(email);

            var userDto = new UserDto
            {
                DisplayName = user.DisplayName,
                Email = user.Email!,
                Token = accessToken,
                RefreshToken = refreshToken
            };

            // Send Welcome Email
            await _mailSettingsServices.SendEmailAsync(new Email
            {
                To = user.Email!,
                Subject = "Welcome!",
                Body = "Your account has been successfully created."
            });

            return AuthResult.Success(userDto);
        }

        // Validate Business Rules Before Creating User     
        private async Task<AuthResult> ValidateSignUpAsync(SignUpStepOneDto stepOneDto)
        {
            var errors = new Dictionary<string, string>();

            // Data-driven validation: define all checks in a single list

            var checks = new List<(string Field, Func<Task<bool>> Condition, string Message)>
{
             ("confirmPassword",  () => Task.FromResult(stepOneDto.Password != stepOneDto.ConfirmPassword), "Those passwords didn't match. Try again"),
             ("email", async () => await _userManager.FindByEmailAsync(stepOneDto.Email) != null, "Email already exists"),
             ("userName", async () => await _userManager.FindByNameAsync(stepOneDto.UserName) != null, "Username already exists")
};

            // Loop through each check and add an error if the condition is true

            foreach (var check in checks)
            {
                if (await check.Condition())
                    errors[check.Field] = check.Message;
            }

            return errors.Any() ? AuthResult.Fail(errors) : AuthResult.Success();
        }

        #endregion

        #region Log In

        public async Task<AuthResult> LogInAsync(LoginDto loginDto)
        {
            // 1. Check on an email that entered
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user is null)
                return AuthResult.Fail(message: "Invalid email");

            // 2. Check On The Password that entered
            var passwordValidation = await _signInManager.CheckPasswordSignInAsync(user!, loginDto.Password, false);

            if (!passwordValidation.Succeeded)
                return AuthResult.Fail(message: "Invalid password");

            var (accessToken, refreshToken) = await _authServices.CreateTokenAsync(user, _userManager);

            // 3. Return UserDto
            var userDto = new UserDto
            {
                DisplayName = user!.DisplayName,
                Email = user.Email!,
                Token = accessToken,
                RefreshToken = refreshToken
            };

            // 4. Send login Alert Email
            await _mailSettingsServices.SendEmailAsync(new Email
            {
                To = user.Email!,
                Subject = "Login Alert",
                Body = $"Hello, {user.DisplayName}\n\n Your account was just logged in successfully "
            });

            return AuthResult.Success(userDto);
        }

        #endregion

        #region Sign Out

        public async Task SignOutAsync(string token)
        {
            // Create a JWT handler to read token
            var hander = new JwtSecurityTokenHandler();

            // Parse the JWT token so we can read its expiration date and claims
            var JWTToken = hander.ReadJwtToken(token);

            // Calculate how much time is left until token expires
            var ttl = JWTToken.ValidTo - DateTime.UtcNow;             // ttl -> Time To Live 

            // If the token has already expired, no need to blacklist it
            if (ttl <= TimeSpan.Zero)
                return;

            // Add this token to the Redis "blacklist" so it cannot be used again
            // TTL = remaining lifetime of the token (so Redis removes it automatically after it expires)
            await _database.StringSetAsync($"blackList: {token}", 1, ttl);

        }

        // Effect: Any API request that includes this token will now be rejected

        #endregion

        #region Forgot Password

        public async Task SendResetPasswordUrlEmailAsync(ForgotPasswordDto forgotPasswordDto, string scheme, string host)
        {
            var user = await _userManager.FindByEmailAsync(forgotPasswordDto.Email);

            if (user is null)
                return;

             var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = WebUtility.UrlEncode(token);

            var resetUrl = $"{scheme}://{host}/reset-password?email={forgotPasswordDto.Email}&token={encodedToken}";

            // Send Email
            await _mailSettingsServices.SendEmailAsync(new Email
            {
                To = forgotPasswordDto.Email,
                Subject = "Reset Password",
                Body = $"Click this link to reset your password: {resetUrl}"
            });
        }

        #endregion

        #region ResetPassword

        public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var user = await _userManager.FindByEmailAsync (resetPasswordDto.Email);

            if (user is null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            // Decode the token from the URL (it was URL-encoded when sent in the email)
            var decodedToken = WebUtility.UrlDecode(resetPasswordDto.Token);

            // Attempt to reset the user's password using the decoded token and new password
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, resetPasswordDto.NewPassword);
             
            return  result;
        }

        #endregion

    }
}
