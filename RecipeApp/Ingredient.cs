namespace RecipeApp;

public class Ingredient
{
    public string Name { get; private set; }
    public double Amount { get; private set; }
    public string Unit { get; private set; }

    public Ingredient(string name, double amount, string unit)
    {
        Name = name;
        Amount = amount;
        Unit = unit;
    }

    public override string ToString()
    {
        return $"{Amount} {Unit} {Name}";
    }
}
