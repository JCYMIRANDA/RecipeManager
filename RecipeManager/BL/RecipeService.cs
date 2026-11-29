using System;
using System.Collections.Generic;
using System.Linq;
using RecipeManager.DL;

namespace RecipeManager.BL
{
    public class RecipeService
    {
        private readonly RecipeRepository _repository;

        public RecipeService(RecipeRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // ---------- Validation rules ----------
        public bool IsValidText(string? text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        public bool IsValidPositive(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value) && value > 0;
        }

        // ---------- Creating objects ----------
        public Recipe CreateRecipe(string name, string category, int cookingTime)
        {
            if (!IsValidText(name))
            {
                throw new ArgumentException("Recipe name cannot be empty.", nameof(name));
            }

            if (!IsValidText(category))
            {
                throw new ArgumentException("Category cannot be empty.", nameof(category));
            }

            return new Recipe
            {
                Name = name.Trim(),
                Category = category.Trim(),
                CookingTimeMinutes = cookingTime
            };
        }

        public Ingredient CreateIngredient(string name, double quantity, string unit)
        {
            if (!IsValidText(name))
            {
                throw new ArgumentException("Ingredient name cannot be empty.", nameof(name));
            }

            if (!IsValidText(unit))
            {
                throw new ArgumentException("Unit cannot be empty.", nameof(unit));
            }

            return new Ingredient(name.Trim(), quantity, unit.Trim());
        }

        // ---------- Operations ----------
        public void SaveRecipe(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            if (recipe.Id == 0)
            {
                _repository.Add(recipe);
            }
            else
            {
                _repository.Update(recipe);
            }
        }

        public List<Recipe> GetAllRecipes()
        {
            return _repository.GetAll();
        }

        public Recipe? GetRecipeById(int id)
        {
            return _repository.GetById(id);
        }

        public List<Recipe> SearchRecipes(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _repository.GetAll();
            }

            string term = keyword.Trim();

            return _repository.GetAll()
                .Where(r =>
                    (r.Name?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Category?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Ingredients?.Any(i =>
                        (i.Name?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (i.Unit?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)) ?? false))
                .ToList();
        }

        public Recipe? DeleteRecipe(int id)
        {
            Recipe? recipe = _repository.GetById(id);

            if (recipe != null)
            {
                _repository.Remove(recipe);
            }

            return recipe;
        }
    }
}