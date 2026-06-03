using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Poizdui.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = config["IdentityServer:Authority"];
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters.ValidateAudience = false;
            });

        return services;
    }

    public static IServiceCollection AddAngularCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("Angular", policy =>
                policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });
        
        return services;
    }
}