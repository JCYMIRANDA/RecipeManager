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
        private readonly List<Recipe> recipes;
        private int nextId = 1;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public RecipeRepository(string? filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "recipes.json");
            recipes = LoadFromFile();
            nextId = recipes.Count > 0 ? recipes.Max(r => r.Id) + 1 : 1;
        }

        private List<Recipe> LoadFromFile()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Recipe>();
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Recipe>>(json, _jsonOptions) ?? new List<Recipe>();
        }

        private void SaveToFile()
        {
            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonSerializer.Serialize(recipes, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }

        public void Add(Recipe recipe)
        {
            recipe.Id = nextId;
            nextId++;
            recipes.Add(recipe);
            SaveToFile();
        }

        public void Save()
        {
            SaveToFile();
        }

        public List<Recipe> GetAll()
        {
            return recipes;
        }

        public Recipe? GetById(int id)
        {
            return recipes.FirstOrDefault(r => r.Id == id);
        }

        public void Remove(Recipe recipe)
        {
            recipes.Remove(recipe);
            SaveToFile();
        }
    }
}