namespace AIN.API.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }

        public ApiResponse(int statusCode, string? message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetGetMessageFromStatusCode(statusCode);
        }

        private string? GetGetMessageFromStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "BadRequest",
                401 => "UnAuthorized",
                404 => "NotFound",
                500 => "Internal Server Error",
                _ => null
            };
        }
    }
}
