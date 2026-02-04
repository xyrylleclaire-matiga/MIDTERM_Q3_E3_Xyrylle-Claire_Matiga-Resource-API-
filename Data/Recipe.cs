using ResourceApi.Data;

namespace ResourceApi.Models;

public class Recipe
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string InternalComments { get; set; } = string.Empty;
    public string Instruction { get; set; } = string.Empty;

    // Ito ang kailangan para gumana yung .Include(r => r.Ingredients)
    public List<Ingredient> Ingredients { get; set; } = new();
}