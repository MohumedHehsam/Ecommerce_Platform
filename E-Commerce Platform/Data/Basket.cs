public class Basket
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
}