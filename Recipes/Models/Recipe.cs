using System.ComponentModel.DataAnnotations;

namespace Recipes.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву рецепта")]
    [StringLength(200, ErrorMessage = "Назва рецепта не може перевищувати 200 символів")]
    public string Name { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Опис рецепта не може перевищувати 1000 символів")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Зазначте інгредієнти рецепта")]
    [StringLength(1000, ErrorMessage = "Опис інгредієнтів не може перевищувати 1000 символів")]
    public string Ingredients { get; set; } = "";

    [Range(1, 1440, ErrorMessage = "Час приготування має бути від 1 до 1440 хвилин")]
    public int CookingTimeMinutes { get; set; }

    public DateOnly CreatedOn { get; set; }

    public DateOnly? LastCookedOn { get; set; }

    public RecipeDifficulty Difficulty { get; set; }
}