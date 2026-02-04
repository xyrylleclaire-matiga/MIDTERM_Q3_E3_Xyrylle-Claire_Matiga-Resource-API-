namespace ResourceApi.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
    public string UnitofMeasure { get; set; } = string.Empty;
    public int RecipeId { get; set; } // Foreign Key
}