using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceApi.Data;
using ResourceApi.Models;

namespace ResourceApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Kailangan ng Token para makita ang Adobo
public class RecipesController(ResourceDbContext context) : ControllerBase
{
    // GET: api/Recipes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recipe>>> GetRecipes()
    {
        // Isasama natin ang Ingredients para makita mo yung Chicken at Soy Sauce
        return await context.Recipes
            .Include(r => r.Ingredients)
            .ToListAsync();
    }

    // GET: api/Recipes/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Recipe>> GetRecipe(int id)
    {
        var recipe = await context.Recipes
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound("Wala kaming ganyang ulam dito.");
        }

        return recipe;
    }
}