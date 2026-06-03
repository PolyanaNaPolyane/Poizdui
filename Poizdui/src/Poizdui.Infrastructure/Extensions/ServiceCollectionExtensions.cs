using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Poizdui.Domain.Entities;
using Poizdui.Infrastructure.Interfaces;
using Poizdui.Infrastructure.Services;
using Poizdui.Infrastructure.Settings;

namespace Poizdui.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PayPalOptions>(configuration.GetSection(PayPalOptions.SectionName));
        services.Configure<OllamaOptions>(configuration.GetSection(OllamaOptions.SectionName));
        services.Configure<GoogleWalletOptions>(configuration.GetSection(GoogleWalletOptions.SectionName));

        var connectionString = configuration.GetConnectionString("PoizduiDatabase");

        services.AddDbContext<ApplicationContext>(builder => builder.UseSqlServer(connectionString));

        services.AddScoped<IApplicationContext>(provider =>
            provider.GetRequiredService<ApplicationContext>());

        services
            .AddIdentityCore<User>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationContext>();

        services.AddHttpClient("PayPal");
        services.AddScoped<IPayPalService, PayPalService>();
        services.AddHostedService<TicketExpiryService>();

        services.AddHttpClient("Ollama");
        services.AddScoped<IChatService, OllamaChatService>();

        services.AddScoped<IGoogleWalletService, GoogleWalletService>();

        return services;
    }
}