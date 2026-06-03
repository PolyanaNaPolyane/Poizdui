using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Poizdui.Application.Interfaces;
using Poizdui.Application.Services;

namespace Poizdui.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<ITrainService, TrainService>();
        services.AddScoped<IStationService, StationService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IRouteService, RouteService>();

        return services;
    }
}