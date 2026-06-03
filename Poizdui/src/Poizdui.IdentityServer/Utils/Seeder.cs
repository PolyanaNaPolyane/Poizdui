using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Poizdui.Domain.Entities;
using Poizdui.Infrastructure.Services;

namespace Poizdui.IdentityServer.Utils;

public static class Seeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();
        var applicationDb = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await applicationDb.Database.MigrateAsync();

        var configurationDb = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
        await configurationDb.Database.MigrateAsync();

        var persistedGrantDb = scope.ServiceProvider.GetRequiredService<PersistedGrantDbContext>();
        await persistedGrantDb.Database.MigrateAsync();

        if (!await configurationDb.IdentityResources.AnyAsync())
        {
            foreach (var resource in Config.IdentityResources)
            {
                configurationDb.IdentityResources.Add(resource.ToEntity());
            }
        }

        if (!await configurationDb.ApiScopes.AnyAsync())
        {
            foreach (var apiScope in Config.ApiScopes)
            {
                configurationDb.ApiScopes.Add(apiScope.ToEntity());
            }
        }

        if (!await configurationDb.Clients.AnyAsync())
        {
            foreach (var client in Config.Clients(configuration))
            {
                configurationDb.Clients.Add(client.ToEntity());
            }
        }

        await configurationDb.SaveChangesAsync();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>
                {
                    Name = role
                });
            }
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        const string testEmail = "test@poizdui.ua";
        if (await userManager.FindByEmailAsync(testEmail) is null)
        {
            var seedUser = new User
            {
                UserName = testEmail,
                Email = testEmail,
                EmailConfirmed = true,
                FirstName = "Test",
                LastName = "User",
                RegistrationDate = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow
            };
            await userManager.CreateAsync(seedUser, "Test1234!");
            await userManager.AddToRoleAsync(seedUser, Domain.Constants.Roles.Admin);
            await userManager.AddToRoleAsync(seedUser, Domain.Constants.Roles.Moderator);
        }
    }

    private static IEnumerable<string> Roles =>
    [
        Domain.Constants.Roles.Admin, Domain.Constants.Roles.Moderator, Domain.Constants.Roles.User
    ];
}