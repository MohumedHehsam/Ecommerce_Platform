using System.ComponentModel.DataAnnotations;

public class UserRegisterDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}