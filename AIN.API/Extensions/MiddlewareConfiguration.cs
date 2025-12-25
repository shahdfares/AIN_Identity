using AIN.API.Middleware;
using Microsoft.Extensions.FileProviders;

namespace AIN.API.Extensions
{
    public static class MiddlewareConfiguration
    {
        public static WebApplication MiddlewareConfigurations(this WebApplication app)
        {

            app.UseMiddleware<ExceptionMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStatusCodePagesWithReExecute("/Errors/{0}");

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseCors("default");

            app.UseAuthentication();

            app.UseMiddleware<JwtBlacklistMiddleware>();

            app.UseAuthorization();

            app.MapControllers();

          //  app.MapHub<CommunityServiceHub>("/hub/community");

            return app;
        }
    }
}
