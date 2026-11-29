using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using RecipeManager.BL;

namespace RecipeManager.DL
{
    public class RecipeRepository
    {
        private readonly string _filePath;
        private readonly List<Recipe> _recipes;
        private int _nextId;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public RecipeRepository(string? filePath = null)
        {
            string defaultFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "RecipeManager");

            _filePath = filePath ?? Path.Combine(defaultFolder, "recipes.json");
            _recipes = LoadFromFile();
            _nextId = _recipes.Count > 0 ? _recipes.Max(r => r.Id) + 1 : 1;
        }

        private List<Recipe> LoadFromFile()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Recipe>();
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Recipe>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<Recipe>>(json, _jsonOptions) ?? new List<Recipe>();
            }
            catch (JsonException)
            {
                return new List<Recipe>();
            }
        }

        private void SaveToFile()
        {
            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonSerializer.Serialize(_recipes, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }

        public void Add(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            if (_recipes.Contains(recipe) || (recipe.Id != 0 && _recipes.Any(r => r.Id == recipe.Id)))
            {
                throw new InvalidOperationException("Recipe already exists in the repository. Use Update instead.");
            }

            recipe.Id = _nextId++;
            _recipes.Add(recipe);
            SaveToFile();
        }

        public void Update(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            int index = _recipes.FindIndex(r => r.Id == recipe.Id);
            if (index < 0)
            {
                throw new KeyNotFoundException($"Recipe with ID {recipe.Id} was not found.");
            }

            _recipes[index] = recipe;
            SaveToFile();
        }

        public List<Recipe> GetAll()
        {
            return _recipes.ToList();
        }

        public Recipe? GetById(int id)
        {
            return _recipes.FirstOrDefault(r => r.Id == id);
        }

        public void Remove(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            if (_recipes.Remove(recipe))
            {
                SaveToFile();
            }
        }
    }
}