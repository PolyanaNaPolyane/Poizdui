using Microsoft.EntityFrameworkCore;
using Poizdui.Api.Extensions;
using Poizdui.Api.Utils;
using Poizdui.Application.Extensions;
using Poizdui.Infrastructure.Extensions;
using Poizdui.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAngularCors();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddApiAuthentication(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using (var scope = app.Services.CreateAsyncScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await db.Database.MigrateAsync();
        await Seeder.SeedAsync(db);
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Angular");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();