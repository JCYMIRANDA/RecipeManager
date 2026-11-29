/* =====================================================
   RecipeManagerDb v2 - tugma sa Recipe.cs at Ingredient.cs
   NOTE: buburahin nito ang mga lumang table/procedure
   mula sa unang script.
   ===================================================== */
IF DB_ID('RecipeManagerDb') IS NULL
    CREATE DATABASE RecipeManagerDb;
GO
USE RecipeManagerDb;
GO

/* ---------- Linisin ang luma ---------- */
DROP VIEW IF EXISTS vw_RecipeList;
DROP PROCEDURE IF EXISTS sp_AddRecipe;
DROP PROCEDURE IF EXISTS sp_UpdateRecipe;
DROP PROCEDURE IF EXISTS sp_DeleteRecipe;
DROP PROCEDURE IF EXISTS sp_AddRecipeIngredient;
DROP PROCEDURE IF EXISTS sp_GetRecipeDetails;
DROP PROCEDURE IF EXISTS sp_SearchRecipes;
DROP TABLE IF EXISTS RecipeSteps;
DROP TABLE IF EXISTS RecipeIngredients;
DROP TABLE IF EXISTS Recipes;
DROP TABLE IF EXISTS Ingredients;
DROP TABLE IF EXISTS Units;
DROP TABLE IF EXISTS Categories;
GO

/* ---------- TABLES ---------- */

CREATE TABLE Recipes (
    Id                 INT IDENTITY(1,1) PRIMARY KEY,
    Name               NVARCHAR(200) NOT NULL,
    Category           NVARCHAR(100) NOT NULL,
    CookingTimeMinutes INT NOT NULL DEFAULT 0 CHECK (CookingTimeMinutes >= 0)
);

CREATE TABLE RecipeIngredients (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId  INT NOT NULL
        CONSTRAINT FK_RecipeIngredients_Recipes
        REFERENCES Recipes(Id) ON DELETE CASCADE,
    Name      NVARCHAR(150) NOT NULL,
    Quantity  FLOAT NOT NULL CHECK (Quantity > 0),
    Unit      NVARCHAR(50) NOT NULL DEFAULT ''
);

CREATE TABLE RecipeSteps (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId    INT NOT NULL
        CONSTRAINT FK_RecipeSteps_Recipes
        REFERENCES Recipes(Id) ON DELETE CASCADE,
    StepOrder   INT NOT NULL,
    Instruction NVARCHAR(1000) NOT NULL
);
GO

CREATE INDEX IX_RecipeIngredients_RecipeId ON RecipeIngredients(RecipeId);
CREATE INDEX IX_RecipeSteps_RecipeId       ON RecipeSteps(RecipeId, StepOrder);
GO

/* ---------- SAMPLE DATA ---------- */

INSERT INTO Recipes (Name, Category, CookingTimeMinutes)
VALUES (N'Chicken Adobo', N'Dinner', 55);

DECLARE @Id INT = SCOPE_IDENTITY();

INSERT INTO RecipeIngredients (RecipeId, Name, Quantity, Unit) VALUES
 (@Id, N'Chicken',    1,   N'kg'),
 (@Id, N'Soy sauce',  0.5, N'cup'),
 (@Id, N'Vinegar',    0.5, N'cup'),
 (@Id, N'Garlic',     6,   N'cloves'),
 (@Id, N'Bay leaves', 3,   N'pcs');

INSERT INTO RecipeSteps (RecipeId, StepOrder, Instruction) VALUES
 (@Id, 1, N'Marinate chicken in soy sauce and garlic for 30 minutes.'),
 (@Id, 2, N'Add vinegar and bay leaves, then bring to a boil.'),
 (@Id, 3, N'Simmer for 30-40 minutes until tender and sauce thickens.');
GO

-- Test:
-- SELECT * FROM Recipes;
-- SELECT * FROM RecipeIngredients;
-- SELECT * FROM RecipeSteps;
USE RecipeManagerDb;
GO
SELECT * FROM Recipes;
SELECT * FROM RecipeIngredients;
SELECT * FROM RecipeSteps;