using AIN.API.Extensions;

namespace AIN.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var webApplicationBuilder = WebApplication.CreateBuilder(args);

            #region Configuration Services

            webApplicationBuilder.Services.AddApplicationService(webApplicationBuilder.Configuration);
            webApplicationBuilder.Services.AddIdentityServices(webApplicationBuilder.Configuration);

            #endregion

            var app = webApplicationBuilder.Build();

            #region Databases Initialization

            await app.InitializeAINContextAsync();

            #endregion

            #region Kestrel Configuration

             app.MiddlewareConfigurations();

            app.MinimalAPI();

            #endregion

            app.Run();
        }
    }
}
