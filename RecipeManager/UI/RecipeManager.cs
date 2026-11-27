using System.Reflection;
using RecipeManager.BL;
using RecipeManager.DL;

namespace RecipeManager.UI;

public partial class frmRecipeManager : Form
{
    private readonly RecipeService _recipeService;
    private List<Recipe> _currentRecipes = [];
    private int? _editingRecipeId;
    private bool _suppressSelectionChanged;

    public frmRecipeManager() : this(new RecipeService(new RecipeRepository()))
    {
    }

    public frmRecipeManager(RecipeService recipeService)
    {
        _recipeService = recipeService;
        InitializeComponent();
        Load += FrmRecipeManager_Load;
    }

    private void FrmRecipeManager_Load(object? sender, EventArgs e)
    {
        cmbFilterCategory.Items.Clear();
        cmbFilterCategory.Items.Add("All Categories");
        foreach (var item in cmbCategory.Items)
        {
            cmbFilterCategory.Items.Add(item!);
        }

        cmbFilterCategory.SelectedIndex = 0;
        if (cmbCategory.Items.Count > 0)
        {
            cmbCategory.SelectedIndex = 0;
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
        cmbFilterCategory.SelectedIndex = 0;
        chkFavoritesOnly.Checked = false;
        RefreshGrid();
    }

    private List<Recipe> LoadRecipesFromService()
    {
        var type = _recipeService.GetType();
        string[] candidateMethods = ["GetAllRecipes", "GetAll", "GetRecipes", "LoadAll", "GetRecipeList"];

        foreach (var methodName in candidateMethods)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, Type.EmptyTypes);
            if (method is not null && method.Invoke(_recipeService, null) is IEnumerable<Recipe> list)
            {
                return list.ToList();
            }
        }

        return [];
    }

    private void SaveRecipeToService(Recipe recipe, bool isNew)
    {
        var type = _recipeService.GetType();
        string[] candidateMethods = isNew
            ? ["AddRecipe", "Add", "CreateRecipe", "Create", "SaveRecipe", "Save"]
            : ["UpdateRecipe", "Update", "EditRecipe", "Edit", "SaveRecipe", "Save"];

        foreach (var methodName in candidateMethods)
        {
            var method = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 1 &&
                                     m.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(Recipe)));
            if (method is not null)
            {
                method.Invoke(_recipeService, [recipe]);
                return;
            }
        }

        throw new InvalidOperationException(
            "Hindi nahanap ang save/add/update method sa RecipeService. I-paste ang RecipeService.cs para mai-wire nang direkta.");
    }

    private void DeleteRecipeInService(Recipe recipe)
    {
        var type = _recipeService.GetType();
        string[] candidateMethods = ["DeleteRecipe", "Delete", "RemoveRecipe", "Remove"];

        foreach (var methodName in candidateMethods)
        {
            var byId = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 1 &&
                                     m.GetParameters()[0].ParameterType == typeof(int));
            if (byId is not null)
            {
                byId.Invoke(_recipeService, [recipe.Id]);
                return;
            }

            var byEntity = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 1 &&
                                     m.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(Recipe)));
            if (byEntity is not null)
            {
                byEntity.Invoke(_recipeService, [recipe]);
                return;
            }
        }

        throw new InvalidOperationException(
            "Hindi nahanap ang delete/remove method sa RecipeService. I-paste ang RecipeService.cs para mai-wire nang direkta.");
    }

    private static string FormatIngredients(List<Ingredient>? ingredients)
    {
        if (ingredients is null || ingredients.Count == 0)
        {
            return string.Empty;
        }

        return string.Join(
            Environment.NewLine,
            ingredients.Select(ing => $"{ing.Quantity} {ing.Unit} {ing.Name}".Trim()));
    }

    private static List<Ingredient> ParseIngredients(string text)
    {
        var result = new List<Ingredient>();

        var lines = text
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0);

        foreach (var line in lines)
        {
            string clean = line.StartsWith("- ") ? line[2..].Trim() : line;
            string[] parts = clean.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 3 && double.TryParse(parts[0], out double qty))
            {
                string unit = parts[1];
                string name = string.Join(" ", parts[2..]);
                result.Add(new Ingredient(name, qty, unit));
            }
            else if (parts.Length >= 2 && double.TryParse(parts[0], out double qtyOnly))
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

        var all = LoadRecipesFromService();

        _currentRecipes = all
            .Where(r =>
                (string.IsNullOrWhiteSpace(category) || category == "All Categories" ||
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
        if (_suppressSelectionChanged || dgvRecipes.CurrentRow?.DataBoundItem is null)
        {
            return;
        }

        var row = dgvRecipes.CurrentRow.DataBoundItem;
        var idProp = row.GetType().GetProperty("Id");
        if (idProp?.GetValue(row) is not int id)
        {
            return;
        }

        var recipe = _currentRecipes.FirstOrDefault(r => r.Id == id);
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
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Ilagay ang pangalan ng recipe.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return;
        }

        string category = cmbCategory.SelectedItem?.ToString() ?? "Main Course";
        int totalCookTime = (int)numPrep.Value + (int)numCook.Value;

        try
        {
            bool isNew = !_editingRecipeId.HasValue;
            var recipe = isNew
                ? new Recipe()
                : (_currentRecipes.FirstOrDefault(r => r.Id == _editingRecipeId.Value) ?? new Recipe());

            recipe.Name = name;
            recipe.Category = category;
            recipe.CookingTimeMinutes = totalCookTime;
            recipe.Ingredients = ParseIngredients(txtIngredients.Text);
            recipe.Steps = txtInstructions.Text
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToList();

            if (!isNew && _editingRecipeId.HasValue)
            {
                recipe.Id = _editingRecipeId.Value;
            }

            SaveRecipeToService(recipe, isNew);

            MemberInfo? repoMember = _recipeService.GetType().GetProperty("Repository");
            repoMember ??= _recipeService.GetType().GetField("_repository", BindingFlags.NonPublic | BindingFlags.Instance);

            object? repoObj = repoMember switch
            {
                PropertyInfo p => p.GetValue(_recipeService),
                FieldInfo f => f.GetValue(_recipeService),
                _ => null
            };
            repoObj?.GetType().GetMethod("Save")?.Invoke(repoObj, null);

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

        var recipe = _currentRecipes.FirstOrDefault(r => r.Id == _editingRecipeId.Value);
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
            DeleteRecipeInService(recipe);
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
            var idProp = row.DataBoundItem?.GetType().GetProperty("Id");
            if (idProp?.GetValue(row.DataBoundItem) is int rowId && rowId == id)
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