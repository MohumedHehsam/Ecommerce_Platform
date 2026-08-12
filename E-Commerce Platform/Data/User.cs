public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public Basket? Basket { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}