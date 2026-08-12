using System.ComponentModel.DataAnnotations;

public class UserLoginDto
{
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}