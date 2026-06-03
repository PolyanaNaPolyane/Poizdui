using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Poizdui.Application.DTOs;
using Poizdui.Application.Interfaces;
using Poizdui.Domain;
using Poizdui.Domain.Entities;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Application.Services;

public class AdminService(IApplicationContext context, UserManager<User> userManager) : IAdminService
{
    public async Task<ServiceResult<IReadOnlyList<AdminUserDto>>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users
            .Select(u => new AdminUserDto(
                u.Id, 
                u.FirstName, 
                u.LastName, 
                u.Email ?? "", 
                u.RegistrationDate))
            .ToListAsync(cancellationToken);

        return ServiceResult<IReadOnlyList<AdminUserDto>>.Success(users);
    }

    public async Task<ServiceResult<AdminUserDto>> CreateUserAsync(AdminUpsertUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
            return ServiceResult<AdminUserDto>.BadRequest("Ім'я та прізвище є обов'язковими!");

        if (string.IsNullOrWhiteSpace(dto.Password))
            return ServiceResult<AdminUserDto>.BadRequest("Пароль є обов'язковим!");

        if (string.IsNullOrWhiteSpace(dto.Email) || !Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return ServiceResult<AdminUserDto>.BadRequest("Некоректний формат Email!");

        var existingUser = await userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return ServiceResult<AdminUserDto>.BadRequest("Користувач з таким Email вже існує.");

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            UserName = dto.Email,
            RegistrationDate = DateTime.UtcNow,
            LastLogin = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return ServiceResult<AdminUserDto>.BadRequest(result.Errors.First().Description);

        return ServiceResult<AdminUserDto>.Success(new AdminUserDto(user.Id, user.FirstName, user.LastName, user.Email, user.RegistrationDate));
    }

    public async Task<ServiceResult<AdminUserDto>> UpdateUserAsync(Guid id, AdminUpsertUserDto dto)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null) 
            return ServiceResult<AdminUserDto>.NotFound("Користувача не знайдено.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Email = dto.Email;
        user.UserName = dto.Email;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return ServiceResult<AdminUserDto>.BadRequest(updateResult.Errors.First().Description);

        return ServiceResult<AdminUserDto>.Success(new AdminUserDto(user.Id, user.FirstName, user.LastName, user.Email, user.RegistrationDate));
    }

    public async Task<ServiceResult> DeleteUserAsync(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null) 
            return ServiceResult.NotFound("Користувача не знайдено.");
        
        if (!string.IsNullOrEmpty(user.Email))
        {
            var hasActiveTickets = await context.Tickets.AnyAsync(t => t.Email == user.Email);
            if (hasActiveTickets)
            {
                return ServiceResult.BadRequest("Неможливо видалити користувача, оскільки в системі зафіксовано куплені ним квитки!");
            }
        }

        var userReviews = context.Reviews.Where(r => r.UserId == id);
        context.Reviews.RemoveRange(userReviews);
        await context.SaveChangesAsync();

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return ServiceResult.BadRequest(result.Errors.First().Description);
        
        return ServiceResult.Success();
    }

    public async Task<ServiceResult<IReadOnlyList<AdminRouteStatsDto>>> GetServiceStatsAsync(CancellationToken cancellationToken = default)
    {
        var paidTickets = context.Tickets.Where(t => t.Status == Poizdui.Domain.Enums.TicketStatus.Confirmed);

        var ticketGroups = await paidTickets
            .GroupBy(t => t.TrainId)
            .Select(g => new { TrainId = g.Key, TicketsCount = g.Count(), TotalEarnings = g.Sum(t => t.Price) })
            .ToListAsync(cancellationToken);

        var resultList = new List<AdminRouteStatsDto>();

        foreach (var group in ticketGroups)
        {
            var schedule = await context.Schedules.FirstOrDefaultAsync(s => s.TrainId == group.TrainId, cancellationToken);
            if (schedule != null)
            {
                var route = await context.Routes
                    .Include(r => r.OriginStation)
                    .Include(r => r.DestinationStation)
                    .FirstOrDefaultAsync(r => r.Id == schedule.RouteId, cancellationToken);

                if (route != null && route.OriginStation != null && route.DestinationStation != null)
                {
                    resultList.Add(new AdminRouteStatsDto(route.OriginStation.City, route.DestinationStation.City, group.TicketsCount, group.TotalEarnings));
                }
            }
        }

        return ServiceResult<IReadOnlyList<AdminRouteStatsDto>>.Success(resultList.OrderByDescending(s => s.TicketsCount).ToList());
    }
}