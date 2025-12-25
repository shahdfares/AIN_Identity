using AIN.Core.DTOs.Identity;

namespace AIN.Core.Entities.Identity
{
    public class AuthResult
    {
        public bool IsSuccess { get; set; }

        // Field-specific errors returned if the operation fails
        public Dictionary<string, string> Errors { get; set; } = new();

        // Returns the user information only if the registration was successful (IsSuccess = true)
        public UserDto? User { get; set; }

    }
}
