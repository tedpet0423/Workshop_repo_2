namespace RecipeApp;

public class Menu
{
    private RecipeBook _recipeBook;
    private InputReader _input = new InputReader();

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
            Console.WriteLine("2. Lägg till recept");
            Console.WriteLine("3. Avsluta");
            Console.Write("Välj: ");
            int choice = int.Parse(Console.ReadLine() ?? "");

            switch (choice)
            {
                case 1:
                    ShowRecipes();
                    break;
                case 2:
                    AddRecipe();
                    break;
                case 3:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Det valet finns inte.");
                    break;
            }
        }
    }

    private void AddRecipe()
    {
        string name = _input.ReadText("Receptets namn: ");
        int portions = _input.ReadNumber("Antal portioner: ");
        Recipe recipe = new Recipe(name, portions);

        // Ett recept måste ha minst en ingrediens.
        bool addMore = true;
        while (addMore)
        {
            string ingredient = _input.ReadText("Ingrediens: ");
            int amount = _input.ReadNumber("Mängd: ");
            string unit = _input.ReadText("Enhet: ");
            recipe.AddIngredient(new Ingredient(ingredient, amount, unit));

            addMore = _input.ReadText("En ingrediens till? (j/n): ").ToLower() == "j";
        }

        _recipeBook.Add(recipe);
        Console.WriteLine($"{recipe.Name} är tillagt.");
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
