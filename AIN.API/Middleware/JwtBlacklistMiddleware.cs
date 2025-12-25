using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace AIN.API.Middleware
{
    public class JwtBlacklistMiddleware
    {
        private readonly RequestDelegate _next;
        private IDatabase _database;
        public JwtBlacklistMiddleware(RequestDelegate next, IConnectionMultiplexer redis)
        {
            // Store the next middleware in the pipeline
            _next = next;
            _database = redis.GetDatabase();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Read the "Authorization" header from the request
            var authHeader = context.Request.Headers["Authorization"].ToString();

            // Only proceed if the header exists and starts with "Bearer "
            if(!authHeader.IsNullOrEmpty() && authHeader.StartsWith("Bearer "))
            {
                // Extract the actual JWT token by removing "Bearer " prefix
                var token = authHeader.Replace("Bearer ", "");

                // Check in Redis if this token is blacklisted
                var isBlacklisted = await _database.KeyExistsAsync($"blacklist:{token}");

                // If token is blacklisted → reject the request immediately
                if (isBlacklisted)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized; // 401 = Unauthorized
                    return; // Stop further execution in the pipeline
                }
            }

            // Token is not blacklisted → continue to the next middleware or controller
            await _next(context);
        }
        
    }
}
