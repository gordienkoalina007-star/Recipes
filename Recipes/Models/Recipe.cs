namespace Recipes.Models;

public class Recipe
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string? Description { get; set; }

    public string Ingredients { get; set; } = "";

    public int CookingTimeMinutes { get; set; }

    public DateOnly CreatedOn { get; set; }

    public DateOnly? LastCookedOn { get; set; }

    public RecipeDifficulty Difficulty { get; set; }
}