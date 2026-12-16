namespace RecipeApp;

public class Recipe
{
    private List<Ingredient> _ingredients = new List<Ingredient>();

    public string Name { get; private set; }
    public int Portions { get; private set; }

    public Recipe(string name, int portions)
    {
        Name = name;
        Portions = portions;
    }

    public void AddIngredient(Ingredient ingredient)
    {
        _ingredients.Add(ingredient);
    }

    public override string ToString()
    {
        return $"{Name} ({Portions} portioner)";
    }
}
