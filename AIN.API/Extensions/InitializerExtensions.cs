using AIN.Core.Contracts.Repository;


namespace AIN.API.Extensions
{
    public static class InitializerExtensions
    {
        public static async Task<WebApplication> InitializeAINContextAsync(this WebApplication app)
        {

            // Ask RunTime Env To Create an Object From AINDbContext Explicitly

            using var scope = app.Services.CreateAsyncScope();
            var service = scope.ServiceProvider;

            var aINContextInitializer = service.GetRequiredService<IAINContextInitializer>();

            var loggerFactory = service.GetRequiredService<ILoggerFactory>();


            try
            {
                await aINContextInitializer.UpdateDatabaseAsync();
                //await aINContextInitializer.SeedAsync();
            }
            catch (Exception ex)
            {
                // 1. Get Error
                var logger = loggerFactory.CreateLogger<Program>();

                // 2. Set Friendly Message
                logger.LogError(ex, "An error has been occurred during the migration");
            }


            return app;
        }
    }
}
