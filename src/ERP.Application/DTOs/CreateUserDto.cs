using System.ComponentModel.DataAnnotations;
using ERP.Domain.Enums;

namespace ERP.Application.DTOs;

public class CreateUserDto
{
    [Required]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
    
    public UserRole Role { get; set; }
}