using RecipeManager.BL;
using RecipeManager.DL;
using RecipeManager.UI;

namespace RecipeManager;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var repository = new RecipeRepository();
        var service = new RecipeService(repository);
        Application.Run(new frmRecipeManager(service));
    }
}