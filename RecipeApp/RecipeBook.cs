namespace RecipeApp;

public class RecipeBook
{
    private List<Recipe> _recipes = new List<Recipe>();

    public void Add(Recipe recipe)
    {
        _recipes.Add(recipe);
    }

    public List<Recipe> GetAll()
    {
        return _recipes;
    }
}
