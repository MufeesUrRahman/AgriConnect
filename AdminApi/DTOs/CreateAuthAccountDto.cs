using System.ComponentModel.DataAnnotations;

namespace AdminApi.DTOs;

public class CreateAuthAccountDto
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(12)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    // Must match the existing profile ID in the role-specific API database.
    // Admin accounts do not have a role-specific profile.
    public int? ProfileId { get; set; }
}
