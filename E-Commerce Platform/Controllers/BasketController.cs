using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
[Tags("Baskets")]

[Authorize]
public class BasketController(ApplicationDbContext context) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


    [HttpGet]
    public async Task<ActionResult<Basket>> GetBasketAsync()
    {
        var basket = await context.Baskets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.UserId == CurrentUserId);

        if (basket is null)
            return NotFound("Basket not found for the current user.");

        return Ok(basket);
    }


    [HttpPost("items")]
    public async Task<ActionResult<Basket>> AddItemToBasketAsync(int productId, int quantity = 1)
    {
        var basket = await context.Baskets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.UserId == CurrentUserId);

        if (basket is null)
        {
            basket = new Basket { UserId = CurrentUserId };
            context.Baskets.Add(basket);
        }

        var basketItem = basket.Items.FirstOrDefault(x => x.ProductId == productId);

        if (basketItem is null)
        {
            basket.Items.Add(new BasketItem { ProductId = productId, Quantity = quantity });
        }
        else
        {
            basketItem.Quantity += quantity;
        }

        await context.SaveChangesAsync();
        return Ok(basket);
    }


    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveItemFromBasketAsync(int productId)
    {
        var basket = await context.Baskets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.UserId == CurrentUserId);

        if (basket is null)
            return NotFound("Basket not found.");

        var basketItem = basket.Items.FirstOrDefault(x => x.ProductId == productId);

        if (basketItem is null)
            return NotFound("Item does not exist in the basket.");

        basketItem.Quantity -= 1;

        if (basketItem.Quantity <= 0)
        {
            basket.Items.Remove(basketItem);
        }

        await context.SaveChangesAsync();
        return Ok(basket);
    }


    [HttpDelete]
    public async Task<IActionResult> ClearBasketAsync()
    {
        var basket = await context.Baskets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.UserId == CurrentUserId);

        if (basket is null)
            return NotFound("Basket not found.");

        basket.Items.Clear();
        await context.SaveChangesAsync();

        return NoContent();
    }
}