using System;
using System.Collections.Generic;

namespace RecipeManager.BL
{
    public class Recipe
    {
        private int _cookingTimeMinutes;

        public int Id { get; set; } // Assigned by the Data Layer when saved
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public int CookingTimeMinutes
        {
            get => _cookingTimeMinutes;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(CookingTimeMinutes), "Cooking time cannot be negative.");
                }

                _cookingTimeMinutes = value;
            }
        }

        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public List<string> Steps { get; set; } = new List<string>();
    }
}