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

        public string? Message { get; set; }

        // Returns a failed AuthResult with a dictionary of errors
        public static AuthResult Fail(Dictionary<string, string>? errors = null, string? message = null)
        {
            return new AuthResult
            {
                IsSuccess = false,
                Errors = errors!,
                Message = message
            };
        }

        // Returns a successful AuthResult with optional UserDto
        public static AuthResult Success(UserDto? user = null, string? message = null)
        {
            return new AuthResult
            {
                IsSuccess = true,
                User = user,
               Message = message
            };
        }

    }
}
