using System.Linq.Expressions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("[Controller]")]
[Tags("Products")]
public class ProductController(ApplicationDbContext context, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetAllProducts(string? pName, string? category, decimal? minPrice, decimal? maxPrice, string? orderBy, string orderbyColumn, int pageNumber, int pageSize)
    {
        IQueryable<Product> query = context.Products.Include(x => x.Category);

        if (!string.IsNullOrWhiteSpace(pName))
            query = query.Where(p => p.Name.Contains(pName));

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category.Name == category);
        }
        if (minPrice != default)
            query = query.Where(x => x.Price >= minPrice);
        if (maxPrice != default)
            query = query.Where(x => x.Price <= maxPrice);

        Expression<Func<Product, object>> keySelector = orderbyColumn?.ToLower() switch
        {
            "name" => x => x.Name,
            "price" => x => x.Price,
            _ => x => x.Id
        };

        if (string.Equals(orderBy, "desc", StringComparison.OrdinalIgnoreCase))
            query = query.OrderByDescending(keySelector);
        else
            query = query.OrderBy(keySelector);

        return Ok(await PageList<Product>.CreateAsync(query, pageNumber, pageSize));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateProduct(ProductAddDto p)
    {
        var product = _mapper.Map<Product>(p);
        context.Entry(product).State = EntityState.Added;
        await context.SaveChangesAsync();
        return Created();
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateProduct(ProductUpdateDto product)
    {

        int rowsAffected = await context.Products
             .Where(p => p.Id == product.Id)
             .ExecuteUpdateAsync(setters => setters
                 .SetProperty(p => p.Name, product.Name)
                 .SetProperty(p => p.Price, product.Price)
                 .SetProperty(p => p.CategoryId, product.CategoryId)
                 .SetProperty(p => p.Description, product.Description)
                 .SetProperty(p => p.ImageUrl, product.ImageUrl)
                 .SetProperty(p => p.StockQuantity, product.StockQuantity)
             );

        if (rowsAffected == 0)
            return BadRequest("Product doesn't exist");
        else
            return Ok("product Updated");

    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteProduct(int productId)
    {
        int rowsAffected = await context.Products.Where(p => p.Id == productId).ExecuteDeleteAsync();
        if (rowsAffected == 0)
            return BadRequest("Product doesn't exist");
        else
        return NoContent();
    }
}