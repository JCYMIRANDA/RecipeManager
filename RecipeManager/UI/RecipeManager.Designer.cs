using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RecipeManager.UI
{
    partial class frmRecipeManager
    {
        private IContainer? components;

        private Panel pnlTop = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbFilterCategory = null!;
        private CheckBox chkFavoritesOnly = null!;
        private Button btnClearFilter = null!;

        private SplitContainer splitMain = null!;
        private DataGridView dgvRecipes = null!;

        private Panel pnlEditor = null!;
        private Label lblTitle = null!;
        private TextBox txtTitle = null!;
        private Label lblCategory = null!;
        private ComboBox cmbCategory = null!;
        private Label lblPrep = null!;
        private NumericUpDown numPrep = null!;
        private Label lblCook = null!;
        private NumericUpDown numCook = null!;
        private Label lblServings = null!;
        private NumericUpDown numServings = null!;
        private CheckBox chkFavorite = null!;
        private Label lblIngredients = null!;
        private TextBox txtIngredients = null!;
        private Label lblInstructions = null!;
        private TextBox txtInstructions = null!;

        private FlowLayoutPanel pnlActions = null!;
        private Button btnNew = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();

            pnlTop = new Panel();
            txtSearch = new TextBox();
            cmbFilterCategory = new ComboBox();
            chkFavoritesOnly = new CheckBox();
            btnClearFilter = new Button();

            splitMain = new SplitContainer();
            dgvRecipes = new DataGridView();
            pnlEditor = new Panel();

            lblTitle = new Label();
            txtTitle = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblPrep = new Label();
            numPrep = new NumericUpDown();
            lblCook = new Label();
            numCook = new NumericUpDown();
            lblServings = new Label();
            numServings = new NumericUpDown();
            chkFavorite = new CheckBox();
            lblIngredients = new Label();
            txtIngredients = new TextBox();
            lblInstructions = new Label();
            txtInstructions = new TextBox();

            pnlActions = new FlowLayoutPanel();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();

            pnlTop.SuspendLayout();
            ((ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((ISupportInitialize)dgvRecipes).BeginInit();
            pnlEditor.SuspendLayout();
            ((ISupportInitialize)numPrep).BeginInit();
            ((ISupportInitialize)numCook).BeginInit();
            ((ISupportInitialize)numServings).BeginInit();
            pnlActions.SuspendLayout();
            SuspendLayout();

            string[] categories = new[]
            {
                "Breakfast",
                "Main Course",
                "Side Dish",
                "Dessert",
                "Snack",
                "Quick Meals"
            };

            // pnlTop
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 48;
            pnlTop.Padding = new Padding(10, 10, 10, 6);

            txtSearch.Location = new Point(10, 11);
            txtSearch.Width = 240;
            txtSearch.PlaceholderText = "Search recipes or ingredients...";
            txtSearch.TextChanged += FilterChanged;

            cmbFilterCategory.Location = new Point(260, 11);
            cmbFilterCategory.Width = 150;
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Items.Add("All Categories");
            cmbFilterCategory.Items.AddRange(categories);
            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterCategory.SelectedIndexChanged += FilterChanged;

            chkFavoritesOnly.Location = new Point(422, 13);
            chkFavoritesOnly.AutoSize = true;
            chkFavoritesOnly.Text = "Favorites only";
            chkFavoritesOnly.CheckedChanged += FilterChanged;

            btnClearFilter.Location = new Point(535, 10);
            btnClearFilter.Size = new Size(90, 26);
            btnClearFilter.Text = "Reset";
            btnClearFilter.Click += BtnClearFilter_Click;

            pnlTop.Controls.AddRange(new Control[]
            {
                txtSearch,
                cmbFilterCategory,
                chkFavoritesOnly,
                btnClearFilter
            });

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.SplitterDistance = 430;

            // dgvRecipes
            dgvRecipes.Dock = DockStyle.Fill;
            dgvRecipes.ReadOnly = true;
            dgvRecipes.AllowUserToAddRows = false;
            dgvRecipes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecipes.MultiSelect = false;
            dgvRecipes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecipes.RowHeadersVisible = false;
            dgvRecipes.SelectionChanged += DgvRecipes_SelectionChanged;
            splitMain.Panel1.Controls.Add(dgvRecipes);

            // pnlEditor
            pnlEditor.Dock = DockStyle.Fill;
            pnlEditor.Padding = new Padding(12);
            pnlEditor.AutoScroll = true;

            lblTitle.Text = "Title";
            lblTitle.Location = new Point(12, 12);
            lblTitle.AutoSize = true;

            txtTitle.Location = new Point(12, 32);
            txtTitle.Width = 360;

            lblCategory.Text = "Category";
            lblCategory.Location = new Point(12, 64);
            lblCategory.AutoSize = true;

            cmbCategory.Location = new Point(12, 84);
            cmbCategory.Width = 170;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(categories);

            chkFavorite.Text = "Favorite";
            chkFavorite.Location = new Point(200, 86);
            chkFavorite.AutoSize = true;

            lblPrep.Text = "Prep (min)";
            lblPrep.Location = new Point(12, 118);
            lblPrep.AutoSize = true;

            numPrep.Location = new Point(12, 138);
            numPrep.Width = 95;
            numPrep.Maximum = 1440;

            lblCook.Text = "Cook (min)";
            lblCook.Location = new Point(122, 118);
            lblCook.AutoSize = true;

            numCook.Location = new Point(122, 138);
            numCook.Width = 95;
            numCook.Maximum = 1440;

            lblServings.Text = "Servings";
            lblServings.Location = new Point(232, 118);
            lblServings.AutoSize = true;

            numServings.Location = new Point(232, 138);
            numServings.Width = 95;
            numServings.Minimum = 1;
            numServings.Maximum = 200;
            numServings.Value = 2;

            lblIngredients.Text = "Ingredients (one per line)";
            lblIngredients.Location = new Point(12, 172);
            lblIngredients.AutoSize = true;

            txtIngredients.Location = new Point(12, 192);
            txtIngredients.Size = new Size(360, 110);
            txtIngredients.Multiline = true;
            txtIngredients.ScrollBars = ScrollBars.Vertical;

            lblInstructions.Text = "Instructions";
            lblInstructions.Location = new Point(12, 312);
            lblInstructions.AutoSize = true;

            txtInstructions.Location = new Point(12, 332);
            txtInstructions.Size = new Size(360, 120);
            txtInstructions.Multiline = true;
            txtInstructions.ScrollBars = ScrollBars.Vertical;

            // pnlActions
            pnlActions.Location = new Point(12, 464);
            pnlActions.Size = new Size(360, 38);
            pnlActions.FlowDirection = FlowDirection.LeftToRight;

            btnNew.Text = "New";
            btnNew.Size = new Size(90, 30);
            btnNew.Click += BtnNew_Click;

            btnSave.Text = "Save";
            btnSave.Size = new Size(90, 30);
            btnSave.Click += BtnSave_Click;

            btnDelete.Text = "Delete";
            btnDelete.Size = new Size(90, 30);
            btnDelete.Click += BtnDelete_Click;

            pnlActions.Controls.AddRange(new Control[] { btnNew, btnSave, btnDelete });

            pnlEditor.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle,
                lblCategory, cmbCategory, chkFavorite,
                lblPrep, numPrep, lblCook, numCook, lblServings, numServings,
                lblIngredients, txtIngredients,
                lblInstructions, txtInstructions,
                pnlActions
            });

            splitMain.Panel2.Controls.Add(pnlEditor);

            // Form
            ClientSize = new Size(920, 580);
            MinimumSize = new Size(760, 480);
            Text = "Recipe Manager";
            Controls.Add(splitMain);
            Controls.Add(pnlTop);

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((ISupportInitialize)dgvRecipes).EndInit();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            ((ISupportInitialize)numPrep).EndInit();
            ((ISupportInitialize)numCook).EndInit();
            ((ISupportInitialize)numServings).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}