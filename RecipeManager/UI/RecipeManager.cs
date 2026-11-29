using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using RecipeManager.BL;
using RecipeManager.DL;

namespace RecipeManager.UI
{
    public partial class frmRecipeManager : Form
    {
        private readonly RecipeService _recipeService;
        private List<Recipe> _currentRecipes = new();
        private int? _editingRecipeId;
        private bool _suppressSelectionChanged;

        public frmRecipeManager() : this(new RecipeService(new RecipeRepository()))
        {
        }

        public frmRecipeManager(RecipeService recipeService)
        {
            _recipeService = recipeService ?? throw new ArgumentNullException(nameof(recipeService));
            InitializeComponent();
            Load += FrmRecipeManager_Load;
        }

        private void FrmRecipeManager_Load(object? sender, EventArgs e)
        {
            if (cmbCategory.Items.Count > 0 && cmbCategory.SelectedIndex < 0)
            {
                cmbCategory.SelectedIndex = 0;
            }

            if (cmbFilterCategory.Items.Count > 0 && cmbFilterCategory.SelectedIndex < 0)
            {
                cmbFilterCategory.SelectedIndex = 0;
            }

            bool hasFavorite = typeof(Recipe).GetProperty("IsFavorite") is not null;
            chkFavoritesOnly.Visible = hasFavorite;
            chkFavorite.Visible = hasFavorite;

            RefreshGrid();
            StartNewRecipe();
        }

        private void FilterChanged(object? sender, EventArgs e) => RefreshGrid();

        private void BtnClearFilter_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            if (cmbFilterCategory.Items.Count > 0)
            {
                cmbFilterCategory.SelectedIndex = 0;
            }
            chkFavoritesOnly.Checked = false;
            RefreshGrid();
        }

        private static string FormatIngredients(List<Ingredient>? ingredients)
        {
            if (ingredients is null || ingredients.Count == 0)
            {
                return string.Empty;
            }

            return string.Join(
                Environment.NewLine,
                ingredients.Select(ing => $"{ing.Quantity.ToString(CultureInfo.InvariantCulture)} {ing.Unit} {ing.Name}".Trim()));
        }

        private static List<Ingredient> ParseIngredients(string text)
        {
            var result = new List<Ingredient>();

            var lines = text
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => l.Length > 0);

            foreach (var line in lines)
            {
                string clean = line.StartsWith("- ") ? line[2..].Trim() : line;
                string[] parts = clean.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 3 &&
                    double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double qty) &&
                    qty > 0)
                {
                    string unit = parts[1];
                    string name = string.Join(" ", parts[2..]);
                    result.Add(new Ingredient(name, qty, unit));
                }
                else if (parts.Length >= 2 &&
                         double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double qtyOnly) &&
                         qtyOnly > 0)
                {
                    string name = string.Join(" ", parts[1..]);
                    result.Add(new Ingredient(name, qtyOnly, "pcs"));
                }
                else
                {
                    result.Add(new Ingredient(clean, 1, "pcs"));
                }
            }

            return result;
        }

        private void RefreshGrid()
        {
            string search = txtSearch.Text.Trim();
            string category = cmbFilterCategory.SelectedItem?.ToString() ?? "All Categories";

            List<Recipe> all = _recipeService.GetAllRecipes();

            _currentRecipes = all
                .Where(r =>
                    (string.IsNullOrWhiteSpace(category) ||
                     category == "All Categories" ||
                     string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(search) ||
                     (r.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                     (r.Category?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                     FormatIngredients(r.Ingredients).Contains(search, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(r => r.Name)
                .ToList();

            var rows = _currentRecipes.Select(r => new
            {
                r.Id,
                r.Name,
                r.Category,
                CookingMins = r.CookingTimeMinutes,
                StepsCount = r.Steps?.Count ?? 0
            }).ToList();

            _suppressSelectionChanged = true;
            dgvRecipes.DataSource = rows;
            if (dgvRecipes.Columns["Id"] is not null)
            {
                dgvRecipes.Columns["Id"]!.Visible = false;
            }
            _suppressSelectionChanged = false;
        }

        private void DgvRecipes_SelectionChanged(object? sender, EventArgs e)
        {
            if (_suppressSelectionChanged || dgvRecipes.CurrentRow?.DataBoundItem is not { } row)
            {
                return;
            }

            int? id = row.GetType().GetProperty("Id")?.GetValue(row) as int?;
            if (!id.HasValue)
            {
                return;
            }

            Recipe? recipe = _currentRecipes.FirstOrDefault(r => r.Id == id.Value);
            if (recipe is null)
            {
                return;
            }

            _editingRecipeId = recipe.Id;
            txtTitle.Text = recipe.Name;
            cmbCategory.SelectedItem = cmbCategory.Items.Contains(recipe.Category) ? recipe.Category : "Main Course";
            numPrep.Value = 0;
            numCook.Value = Math.Clamp(recipe.CookingTimeMinutes, numCook.Minimum, numCook.Maximum);
            txtIngredients.Text = FormatIngredients(recipe.Ingredients);
            txtInstructions.Text = recipe.Steps is not null ? string.Join(Environment.NewLine, recipe.Steps) : string.Empty;
        }

        private void BtnNew_Click(object? sender, EventArgs e) => StartNewRecipe();

        private void StartNewRecipe()
        {
            _editingRecipeId = null;
            txtTitle.Clear();
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
            chkFavorite.Checked = false;
            numPrep.Value = 0;
            numCook.Value = 0;
            numServings.Value = 2;
            txtIngredients.Clear();
            txtInstructions.Clear();
            dgvRecipes.ClearSelection();
            txtTitle.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string name = txtTitle.Text.Trim();
            if (!_recipeService.IsValidText(name))
            {
                MessageBox.Show("Ilagay ang pangalan ng recipe.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            string category = cmbCategory.SelectedItem?.ToString() ?? "Main Course";
            int totalCookTime = (int)numPrep.Value + (int)numCook.Value;

            try
            {
                List<Ingredient> ingredients = ParseIngredients(txtIngredients.Text);
                List<string> steps = txtInstructions.Text
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => s.Length > 0)
                    .ToList();

                Recipe recipe;
                if (!_editingRecipeId.HasValue)
                {
                    recipe = _recipeService.CreateRecipe(name, category, totalCookTime);
                }
                else
                {
                    recipe = _recipeService.GetRecipeById(_editingRecipeId.Value) ?? new Recipe { Id = _editingRecipeId.Value };
                    recipe.Name = name;
                    recipe.Category = category;
                    recipe.CookingTimeMinutes = totalCookTime;
                }

                recipe.Ingredients = ingredients;
                recipe.Steps = steps;

                _recipeService.SaveRecipe(recipe);
                _editingRecipeId = recipe.Id;

                RefreshGrid();
                SelectRecipeInGrid(recipe.Id);
                MessageBox.Show("Na-save ang recipe.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!_editingRecipeId.HasValue)
            {
                return;
            }

            Recipe? recipe = _currentRecipes.FirstOrDefault(r => r.Id == _editingRecipeId.Value);
            if (recipe is null)
            {
                return;
            }

            var confirm = MessageBox.Show(
                $"I-delete ang recipe na '{recipe.Name}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _recipeService.DeleteRecipe(recipe.Id);
                RefreshGrid();
                StartNewRecipe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectRecipeInGrid(int id)
        {
            foreach (DataGridViewRow row in dgvRecipes.Rows)
            {
                int? rowId = row.DataBoundItem?.GetType().GetProperty("Id")?.GetValue(row.DataBoundItem) as int?;
                if (rowId == id)
                {
                    _suppressSelectionChanged = true;
                    row.Selected = true;
                    dgvRecipes.CurrentCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                    _suppressSelectionChanged = false;
                    break;
                }
            }
        }
    }
}