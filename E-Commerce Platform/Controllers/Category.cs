using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

[ApiController]
[Route("[Controller]")]
[Tags("Categories")]
[Authorize(Roles="Admin")]
public class CateforyController(ApplicationDbContext context) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> GetAllCategories()
    {
        return Ok(await context.Categories.ToListAsync());
    }

    [HttpDelete("{categoryId}")]
    public async Task<ActionResult> DeleteCategory(int categoryId)
    {
        var foundCategory = context.Categories.FirstOrDefault(x=>x.Id==categoryId);
         if (foundCategory is  null)
        {
            return BadRequest("Category doesn't exist");
        }
        
        context.Entry<Category>(foundCategory).State=EntityState.Deleted;
        await context.SaveChangesAsync();
        return NoContent();
    }
    [HttpPost]
    public async Task<ActionResult> AddCategory(CategoryAddDto category)
    {
        var foundCategory = context.Categories.FirstOrDefault(x=>x.Name==category.Name);
         if (foundCategory is not  null)
        {
            return BadRequest("Category Already exists");
        }
        var newCategory =new Category();
        context.Entry(newCategory).CurrentValues.SetValues(category);
        context.Entry(newCategory).State=EntityState.Added;
        await context.SaveChangesAsync();
        return Created();
    }
}