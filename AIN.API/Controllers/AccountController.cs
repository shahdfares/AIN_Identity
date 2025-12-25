using AIN.API.Errors;
using AIN.Core.Contracts.Services.Identity;
using AIN.Core.DTOs.Identity;
using AIN.Core.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace AIN.API.Controllers
{
    public class AccountController : BaseApiController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserServices _userServices;

        public AccountController(UserManager<ApplicationUser> userManager,
            IUserServices userServices)
        {
            _userManager = userManager;
            _userServices = userServices;
        }

        [HttpPost("signup-stepOne")]
        public async Task<ActionResult> SignUpStepOne([FromBody] SignUpStepOneDto signUpStepOneDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var signupS_One = await _userServices.SignUpStepOneAsync(signUpStepOneDto);

            if (!signupS_One.IsSuccess)
                return BadRequest(new ApiResponse(400, errors: signupS_One.Errors));

            return Ok(signupS_One);

        }

        [HttpPost("verify-otp")]
        public async Task<ActionResult> VerifyOtp([FromBody] VerifyOtpDto verifyOtpDto)
        {
            var result = await _userServices.VerifyOtpAsync(verifyOtpDto);

            if (!result.IsSuccess)
                return BadRequest(new ApiResponse(400));

            return Ok(result);
        }

        [HttpPost("upload-idCard")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> UploadIdCard([FromForm] UploadIdCardDto uploadIdCardDto)
        {
            var result = await _userServices.UploadIdCardsAsync(uploadIdCardDto.Email, uploadIdCardDto.IDCardFront, uploadIdCardDto.IDCardBack);

            if (!result.IsSuccess)
                return BadRequest(new ApiResponse(400));

            return Ok(result);
        }

        [HttpPost("upload-profile-photo")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> UploadProfilePhoto([FromForm] UploadProfilePhotoDto uploadPhotoDto)
        {
            var result = await _userServices.UploadProfilePhotoAsync(uploadPhotoDto.Email, uploadPhotoDto.ProfilePhoto);

            if (!result.IsSuccess)
                return BadRequest(new ApiResponse(400));

            return Ok(result);
        }

        [HttpPost("complete-signup")]
        public async Task<ActionResult> CompleteSignUp(string email)
        {
            var result = await _userServices.CompleteSignUpAsync(email);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")] //Post: /api/Account/login
        public async Task<ActionResult<AuthResult>> Login(LoginDto loginDto)
        {

            var user = await _userServices.LogInAsync(loginDto);

            if (user is null)
                return Unauthorized(new ApiResponse(401));

            return Ok(user);
        }

        [Authorize] // Only logged-in users can call this endpoint
        [HttpPost("signOut")]
        public async Task<ActionResult> SignOutAsync()
        {
            // 1️. Extract the JWT token from the Authorization header
            // Header format: "Authorization: Bearer <token>"
            var authHeader = Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                // If no token is provided, return 400 Bad Request
                return BadRequest(new ApiResponse(404));

            // Remove "Bearer " to get only the token string
            var token = authHeader.Replace("Bearer ", "");

            // 2️. Blacklist the token in Redis
            // This makes the token invalid for future requests
            await _userServices.SignOutAsync(token);

            // 3️. Return success response
            // Note: User account and data remain intact
            return Ok(new { message = "Logged out successfully." });
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto passwordDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var scheme = HttpContext.Request.Scheme;
            var host = HttpContext.Request.Host.Value;

            // Call service, pass HttpContext for dynamic URL
            await _userServices.SendResetPasswordUrlEmailAsync(passwordDto, scheme, host);

            return Ok("A reset link has been sent.");
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var decodedToken = WebUtility.UrlDecode(resetPasswordDto.Token);

            var result = await _userServices.ResetPasswordAsync(resetPasswordDto);

            if (result.Succeeded)
                return Ok("Password changed successfully");


            return BadRequest(result.Errors);
        }

    }  
}
