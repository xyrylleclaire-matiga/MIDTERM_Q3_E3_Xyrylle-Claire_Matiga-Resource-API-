using System;

namespace ResourceApi.Models;
public record RecipeListResponse(int Id, string Title, string Instructions, List<IngredientDto> Ingredie
csharp namespace ResourceApi.Models;
IngredientDto(string Item, string Quantity, string Uom);
