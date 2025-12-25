using AIN.API.Errors;
using AIN.Core.Contracts.Services.Identity.Profile;
using AIN.Core.DTOs.Identity.profile;
using AIN.Core.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AIN.API.Controllers
{

    [Authorize]
    public class ProfileController : BaseApiController
    {
        private readonly IProfileServices _profileServices;

        public ProfileController(IProfileServices profileServices)
        {
            _profileServices = profileServices;
        }

        [HttpGet("my-profile")]
        public async Task<ActionResult> GetMyProfile()
        {
            // Get the current user's ID from the JWT claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse(401));

            var result = await _profileServices.GetMyProfile(userId);

            if (result is null)
                return NotFound(new ApiResponse(404));

            return Ok(result);
        }

        [HttpPut("update-profile")]
        public async Task<ActionResult<AuthResult>> UpdateProfile([FromForm] UpdateProfileDto updateProfileDto)
        {
            // Get the current user's ID from the JWT claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse(401));

            // Call the service method to update the user's profile
            var result = await _profileServices.UpdateProfileAsync(userId, updateProfileDto);

            // If the update failed, return 400 Bad Request with the error messages
            if (!result.IsSuccess)
                return BadRequest(new ApiResponse(400));

            // If successful, return 200 OK with the updated user info / AuthResult
            return Ok(result);
        }

    }
}

