using AIN.API.Errors;
using AIN.Core.Contracts.Services.Identity;
using AIN.Core.DTOs.Identity;
using AIN.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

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

        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost("SignUp")] //Post:/api/Account/SignUp
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<UserDto>> SignUpAsync([FromForm] SignUpDto signUpDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _userServices.SignUpAsync(signUpDto);

            if (result is null)
                return BadRequest(new ApiResponse(400));

            return Ok(result);
        }

        
    }
}
