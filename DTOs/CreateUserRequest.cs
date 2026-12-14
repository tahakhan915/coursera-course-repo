using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.DTOs;

public class CreateUserRequest
{
    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Range(13, 120)]
    public int Age { get; set; }
}
