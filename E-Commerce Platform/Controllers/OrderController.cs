using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

[ApiController]
[Route("[Controller]")]
[Tags("Orders")]

[Authorize]
public class OrderController(ApplicationDbContext context) : ControllerBase
{
    private int CurrentUserId =>
    int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult> CreateOrderAsync(ShippingAddress shippingAddress)
    {
        var userBasket = await context.Baskets.Include(b => b.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(x => x.UserId == CurrentUserId);
        if (userBasket is null)
            return BadRequest("User Doesn't have a Basket");

        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var newOrder = new Order() { UserId = CurrentUserId };
            foreach (var item in userBasket.Items)
            {
                if (item.Product.StockQuantity < item.Quantity)
                    return BadRequest("One of the prodcuts is not available !");
                item.Product.StockQuantity -= item.Quantity;
                newOrder.OrderItems.Add(new OrderItem() { ProductId = item.ProductId, Quantity = item.Quantity, ProductName = item.Product.Name, UnitPrice = item.Product.Price });
            }
            context.Entry(userBasket).State = EntityState.Deleted;
            newOrder.Status = OrderStatus.Pending;
            newOrder.ShippingAddress = shippingAddress;
            context.Entry(newOrder).State = EntityState.Added;
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok("Thanks for Ordering, Have a nice day :)");
        }
        catch 
        {
            await transaction.RollbackAsync();
            return StatusCode(500, "An error occurred while creating the order.");
        }

    }
    [HttpGet]
    public async Task<ActionResult> GetUserOrdersAsync()
    {
        var userOrders = await context.Orders.Where(x => x.UserId == CurrentUserId).ToListAsync();
        if (userOrders.Count == 0)
            return BadRequest("User Doesn't have Orders");

        return Ok(userOrders);
    }
    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus)
    {
        var order = await context.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            NotFound($"Order with Id {orderId} was not found");

        order.Status = orderStatus;
        await context.SaveChangesAsync();
        return Ok("Order state updated");
    }
}