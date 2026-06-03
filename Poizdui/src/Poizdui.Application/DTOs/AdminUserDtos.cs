using System;
using System.ComponentModel.DataAnnotations;

namespace Poizdui.Application.DTOs;

public record AdminUserDto(
    Guid Id, 
    string FirstName, 
    string LastName, 
    string Email,  
    DateTime RegistrationDate
);

public record AdminUpsertUserDto(
    string FirstName, 
    string LastName, 
    string Email, 
    string? Password
);