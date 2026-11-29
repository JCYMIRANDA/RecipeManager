using Microsoft.Data.SqlClient;
using RecipeManager.BL;

namespace RecipeManager.DL
{
    public class RecipeRepository
    {
        private const string DefaultConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=RecipeManagerDb;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _connectionString;

        public RecipeRepository(string? connectionString = null)
        {
            _connectionString = connectionString ?? DefaultConnectionString;
        }

        // ---------- CREATE ----------
        public void Add(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            if (recipe.Id != 0 && RecipeExists(conn, null, recipe.Id))
            {
                throw new InvalidOperationException("Recipe already exists in the repository. Use Update instead.");
            }

            using var tx = conn.BeginTransaction();
            try
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO Recipes (Name, Category, CookingTimeMinutes)
                      OUTPUT INSERTED.Id
                      VALUES (@Name, @Category, @Time);", conn, tx);
                cmd.Parameters.AddWithValue("@Name", recipe.Name);
                cmd.Parameters.AddWithValue("@Category", recipe.Category);
                cmd.Parameters.AddWithValue("@Time", recipe.CookingTimeMinutes);

                recipe.Id = Convert.ToInt32(cmd.ExecuteScalar());

                InsertChildren(conn, tx, recipe);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // ---------- UPDATE ----------
        public void Update(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using var cmd = new SqlCommand(
                    @"UPDATE Recipes
                      SET Name = @Name, Category = @Category, CookingTimeMinutes = @Time
                      WHERE Id = @Id;", conn, tx);
                cmd.Parameters.AddWithValue("@Id", recipe.Id);
                cmd.Parameters.AddWithValue("@Name", recipe.Name);
                cmd.Parameters.AddWithValue("@Category", recipe.Category);
                cmd.Parameters.AddWithValue("@Time", recipe.CookingTimeMinutes);

                if (cmd.ExecuteNonQuery() == 0)
                {
                    throw new KeyNotFoundException($"Recipe with ID {recipe.Id} was not found.");
                }

                // Burahin at i-insert ulit ang ingredients at steps
                using (var del = new SqlCommand(
                    @"DELETE FROM RecipeIngredients WHERE RecipeId = @Id;
                      DELETE FROM RecipeSteps WHERE RecipeId = @Id;", conn, tx))
                {
                    del.Parameters.AddWithValue("@Id", recipe.Id);
                    del.ExecuteNonQuery();
                }

                InsertChildren(conn, tx, recipe);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // ---------- READ ----------
        public List<Recipe> GetAll()
        {
            return LoadRecipes(null);
        }

        public Recipe? GetById(int id)
        {
            return LoadRecipes(id).FirstOrDefault();
        }

        // ---------- DELETE ----------
        public void Remove(Recipe recipe)
        {
            ArgumentNullException.ThrowIfNull(recipe);

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Recipes WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", recipe.Id);
            cmd.ExecuteNonQuery(); // cascade: nabubura rin ang ingredients at steps
        }

        // ---------- HELPERS ----------
        private static bool RecipeExists(SqlConnection conn, SqlTransaction? tx, int id)
        {
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Recipes WHERE Id = @Id;", conn, tx);
            cmd.Parameters.AddWithValue("@Id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static void InsertChildren(SqlConnection conn, SqlTransaction tx, Recipe recipe)
        {
            foreach (var ing in recipe.Ingredients)
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO RecipeIngredients (RecipeId, Name, Quantity, Unit)
                      VALUES (@RecipeId, @Name, @Quantity, @Unit);", conn, tx);
                cmd.Parameters.AddWithValue("@RecipeId", recipe.Id);
                cmd.Parameters.AddWithValue("@Name", ing.Name);
                cmd.Parameters.AddWithValue("@Quantity", ing.Quantity);
                cmd.Parameters.AddWithValue("@Unit", ing.Unit);
                cmd.ExecuteNonQuery();
            }

            for (int i = 0; i < recipe.Steps.Count; i++)
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO RecipeSteps (RecipeId, StepOrder, Instruction)
                      VALUES (@RecipeId, @Order, @Instruction);", conn, tx);
                cmd.Parameters.AddWithValue("@RecipeId", recipe.Id);
                cmd.Parameters.AddWithValue("@Order", i + 1);
                cmd.Parameters.AddWithValue("@Instruction", recipe.Steps[i]);
                cmd.ExecuteNonQuery();
            }
        }

        private List<Recipe> LoadRecipes(int? id)
        {
            var recipes = new Dictionary<int, Recipe>();
            string filter = id.HasValue ? "WHERE Id = @Id" : "";
            string childFilter = id.HasValue ? "WHERE RecipeId = @Id" : "";

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            // Recipes
            using (var cmd = new SqlCommand(
                $"SELECT Id, Name, Category, CookingTimeMinutes FROM Recipes {filter} ORDER BY Id;", conn))
            {
                if (id.HasValue) cmd.Parameters.AddWithValue("@Id", id.Value);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var recipe = new Recipe
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Category = reader.GetString(2),
                        CookingTimeMinutes = reader.GetInt32(3)
                    };
                    recipes[recipe.Id] = recipe;
                }
            }

            // Ingredients
            using (var cmd = new SqlCommand(
                $"SELECT RecipeId, Name, Quantity, Unit FROM RecipeIngredients {childFilter} ORDER BY Id;", conn))
            {
                if (id.HasValue) cmd.Parameters.AddWithValue("@Id", id.Value);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (recipes.TryGetValue(reader.GetInt32(0), out var recipe))
                    {
                        recipe.Ingredients.Add(new Ingredient(
                            reader.GetString(1),
                            reader.GetDouble(2),
                            reader.GetString(3)));
                    }
                }
            }

            // Steps
            using (var cmd = new SqlCommand(
                $"SELECT RecipeId, Instruction FROM RecipeSteps {childFilter} ORDER BY RecipeId, StepOrder;", conn))
            {
                if (id.HasValue) cmd.Parameters.AddWithValue("@Id", id.Value);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (recipes.TryGetValue(reader.GetInt32(0), out var recipe))
                    {
                        recipe.Steps.Add(reader.GetString(1));
                    }
                }
            }

            return recipes.Values.ToList();
        }
    }
}
