using System.Collections.Generic;

namespace RecipeManager.BL
{
    public class Recipe
    {
        public int Id { get; set; } // assigned by the Data Layer when saved
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int CookingTimeMinutes { get; set; }
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public List<string> Steps { get; set; } = new List<string>();
    }
}