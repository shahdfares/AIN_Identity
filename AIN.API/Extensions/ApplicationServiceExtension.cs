using AIN.API.Errors;
using AIN.Application.Services.Identity;
using AIN.Application.Services.Identity.Profile;
using AIN.Application.Services.Locations;
using AIN.Application.Services.Otp;
using AIN.Application.Services.TemUserStorage;
using AIN.Application.ServicesManager.Attachments;
using AIN.Application.ServicesManager.LookUp;
using AIN.Application.ServicesManager.Notifications;
using AIN.Core.Contracts.Repository;
using AIN.Core.Contracts.Services.Attachments;
using AIN.Core.Contracts.Services.Identity;
using AIN.Core.Contracts.Services.Identity.Profile;
using AIN.Core.Contracts.Services.Locations;
using AIN.Core.Contracts.Services.LookUp;
using AIN.Core.Contracts.Services.Notifications;
using AIN.Core.Contracts.Services.Otp;
using AIN.Core.Contracts.Services.TempUserStorage;
using AIN.Core.DTOs.Helper;
using AIN.Core.Entities.Attachments;
using AIN.Core.Entities.Identity;
using AIN.Infrastructure.Data;
using AIN.Infrastructure.Identity.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json.Serialization;

namespace AIN.API.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddBuiltInServices();
            services.AddSwaggerServices();
            services.AddValidationErrorHandling();
            services.AddDbContextServices(configuration);
            services.AddUserDefinedService();
            services.AddAutoMapperServices();
            services.AddAttachmentSettings(configuration);
            services.AddMailSettingsServices(configuration);
            services.AddRedisServices(configuration);
            services.AddRealTimeCors();

            return services;
        }

        private static IServiceCollection AddBuiltInServices(this IServiceCollection services)
        {
            // Add services to the container.

           services.AddControllers()
                .AddJsonOptions(options =>
           {
               options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
               options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

           }); ;

            services.AddSignalR();

            return services;
        }
        private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
           services.AddEndpointsApiExplorer();
           services.AddSwaggerGen();

            return services;
        }
        private static IServiceCollection AddValidationErrorHandling(this IServiceCollection services)
        {

            services.Configure<ApiBehaviorOptions>(options =>
            {

                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(P => P.Value!.Errors.Count() > 0)
                                                         .SelectMany(P => P.Value!.Errors)
                                                         .Select(E => E.ErrorMessage)
                                                         .ToList();

                    var validationResponse = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(validationResponse);
                };
             });

            return services;
        }
        private static IServiceCollection AddDbContextServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AINDbContext>(options =>

            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
             x => x.UseNetTopologySuite()).UseLazyLoadingProxies()

            );

             services.AddDbContext<AINIdentityDbContext>(options =>
           
             options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"),
              x => x.UseNetTopologySuite())
            );
                
            return services;
        }
        private static IServiceCollection AddUserDefinedService(this IServiceCollection services)
        {
           services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped(typeof(IAINContextInitializer), typeof(AINContextInitializer));
            services.AddScoped(typeof(ILookUpServices), typeof(LookUpServices));
            services.AddScoped(typeof(ILocationServices), typeof(LocationServices));
            services.AddScoped(typeof(IAttachmentServices), typeof(AttachmentServices));
            services.AddScoped(typeof(INotificationServices), typeof(NotificationServices));
            services.AddScoped(typeof(IUserServices), typeof(UserServices));
            services.AddTransient(typeof(IMailSettingsServices), typeof(MailSettingsServices));
            services.AddScoped(typeof(ITempUserServices), typeof(TempUserServices));
            services.AddTransient(typeof(IOtpServices), typeof(OtpServices));
            services.AddScoped(typeof(IProfileServices), typeof(ProfileServices));

            return services;
        }
        private static IServiceCollection AddAutoMapperServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));

            return services;
        }
        private static IServiceCollection AddAttachmentSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AttachmentSettings>(

                configuration.GetSection("AttachmentSettings"));

            return services;
        }
        private static IServiceCollection AddMailSettingsServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));

            return services;
        }
        private static IServiceCollection AddRedisServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>((serverProvider) =>
            {
                // Add Connection String
                var connection = configuration.GetConnectionString("Redis");

                return ConnectionMultiplexer.Connect(connection!);
            });

            return services;
        }
        private static IServiceCollection AddRealTimeCors(this IServiceCollection services)
        {
            services.AddCors(o =>
            {
                o.AddPolicy("default", p =>
                {
                    p.AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowAnyOrigin();
                     
                });
            });

            return services;
        }

    }


}
