using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Poizdui.Domain.Enums;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Infrastructure.Services;

public class TicketExpiryService(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<IApplicationContext>();

            var expiredAt = DateTime.UtcNow.AddMinutes(-15);
            var expired = await db.Tickets
                .Where(t => t.Status == TicketStatus.Pending && t.ReservedAt < expiredAt)
                .ToListAsync(stoppingToken);

            if (expired.Count > 0)
            {
                db.Tickets.RemoveRange(expired);
                await db.SaveChangesAsync(stoppingToken);
            }
        }
    }
}