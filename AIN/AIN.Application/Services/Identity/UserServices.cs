using AIN.Core.Contracts.Services.Attachments;
using AIN.Core.Contracts.Services.Identity;
using AIN.Core.DTOs.Identity;
using AIN.Core.Entities.Identity;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace AIN.Application.Services.Identity
{
    public class UserServices : IUserServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAttachmentServices _attachmentServices;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;

        public UserServices(UserManager<ApplicationUser> userManager,
            IAttachmentServices attachmentServices,
            IMapper mapper,
            IAuthServices authServices)
        {
            _userManager = userManager;
            _attachmentServices = attachmentServices;
            _mapper = mapper;
            _authServices = authServices;
        }
        public async Task<AuthResult> SignUpAsync(SignUpDto signUpDto)
        {
            // 1. Validate the input & business rules
            var validationResult = await ValidateSignUpAsync(signUpDto);
            if (!validationResult.IsSuccess)
                return validationResult;

            // 2. Upload Id Cards Files (Font and Back)
            (string? frontUrl, string? backUrl) = await UploadIdCardsAsync(signUpDto);

            // 3️⃣ Handle upload failures
            if (frontUrl == null || backUrl == null)
                return Fail(new Dictionary<string, string> { { "files", "Invalid file format or size" } });

            // 3. Map DTO to AppUser and add system fields
            var user = CreateUser(signUpDto, frontUrl, backUrl);

            // 4️ Create the user in Identity
            var createResult = await CreateUserAsync(user, signUpDto.Password);
            if (!createResult.IsSuccess)
                return createResult;

            // 5️ Generate JWT token and return success result
            return await BuildSuccessResultAsync(user);
        }


        // 1. Validate Business Rules Before Creating User     
        private async Task<AuthResult> ValidateSignUpAsync(SignUpDto signUpDto)
        {
            var errors = new Dictionary<string, string>();

            // Data-driven validation: define all checks in a single list

            var checks = new List<(string Field, Func<Task<bool>> Condition, string Message)>
{
             ("confirmPassword",  () => Task.FromResult(signUpDto.Password != signUpDto.ConfirmPassword), "Passwords do not match"),
             ("email", async () => await _userManager.FindByEmailAsync(signUpDto.Email) != null, "Email already exists"),
             ("userName", async () => await _userManager.FindByNameAsync(signUpDto.UserName) != null, "Username already exists")
};

            // Loop through each check and add an error if the condition is true

            foreach (var check in checks)
            {
                if( await check.Condition())
                    errors[check.Field] = check.Message;
            }

            return errors.Any() ? Fail(errors) : Success();
        }

        // 2. Upload Id Card Image and Return their URLs
        private async Task<(string? frontUrl, string? backUrl)> UploadIdCardsAsync(SignUpDto signUpDto)
        {
            var front = await _attachmentServices.UploadAsync(signUpDto.IDCardFront, "IDCards");
            var back = await  _attachmentServices.UploadAsync(signUpDto.IDCardBack, "IDCards");

            
            return (front, back);  
        }

       // 3. Map DTO to ApplicationUser and Set Default System Field   
        private ApplicationUser CreateUser(SignUpDto signUpDto, string frontUrl, string backUrl)
        {
            var user = _mapper.Map<ApplicationUser>(signUpDto);

            user.IDCardFrontUrl = frontUrl;
            user.IDCardBackUrl = backUrl;
            user.TrustPoints = 0;
            user.Badge = Core.Entities.Enums.TrustBadge.Newcomer;

            return user;
        }

        // 4. Create user in Identity and map errors if failed
        private async Task<AuthResult> CreateUserAsync(ApplicationUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                return Fail(MapIdentityErrors(result));

            return Success();
        }

        // Generate JWT token and return AuthResult with UserDto
        private async Task<AuthResult> BuildSuccessResultAsync(ApplicationUser user)
        {
            var token = await _authServices.CreateTokenAsync(user, _userManager);

            return Success(new UserDto
            {
                DisplayName = user.DisplayName,
                Email = user.Email!,
                Token = token
            });
        }

      
        /* Helper Methods */

        // Returns a failed AuthResult with a dictionary of errors
        private AuthResult Fail(Dictionary<string, string> errors)
        {
            return new AuthResult
            {
                IsSuccess = false,
                Errors = errors
            };
        }

        // Returns a successful AuthResult with optional UserDto
        private AuthResult Success(UserDto? user = null)
        {
            return new AuthResult
            {
                IsSuccess = true,
                User = user
            };
        }

        // Map IdentityResult errors to field-specific dictionary
        private Dictionary<string, string> MapIdentityErrors(IdentityResult result)
        {
            var errors = new Dictionary<string, string>();

            foreach (var error in result.Errors)
            {
                if (error.Code.Contains("Password"))
                    errors["password"] = error.Description;
                else if (error.Code.Contains("Email"))
                    errors["email"] = error.Description;
                else if (error.Code.Contains("UserName"))
                    errors["userName"] = error.Description;
                else
                    errors["identity"] = error.Description;
            }

            return errors;
        }

       
        
        public Task<bool> SignUpStepOneAsync(SignUpStepOneDto stepOneDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> VerifyOtpAsync(VerifyOtpDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
