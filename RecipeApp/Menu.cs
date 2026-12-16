namespace RecipeApp;

public class Menu
{
    private RecipeBook _recipeBook;

    public Menu(RecipeBook recipeBook)
    {
        _recipeBook = recipeBook;
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Visa alla recept");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Skriv en siffra från menyn.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ShowRecipes();
                    break;
                case 2:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Det valet finns inte.");
                    break;
            }
        }
    }

    private void ShowRecipes()
    {
        List<Recipe> recipes = _recipeBook.GetAll();
        if (recipes.Count == 0)
        {
            Console.WriteLine("Det finns inga recept än.");
            return;
        }

        foreach (Recipe recipe in recipes)
        {
            Console.WriteLine(recipe);
        }
    }
}
