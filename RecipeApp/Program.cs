namespace RecipeApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Välkommen till receptsamlingen!");

        RecipeBook recipeBook = new RecipeBook();

        // Exempelrecept, tills det går att lägga till egna.
        Recipe pancakes = new Recipe("Pannkakor", 4);
        pancakes.AddIngredient(new Ingredient("mjöl", 3, "dl"));
        pancakes.AddIngredient(new Ingredient("mjölk", 6, "dl"));
        recipeBook.Add(pancakes);

        Menu menu = new Menu(recipeBook);
        menu.Run();
    }
}
