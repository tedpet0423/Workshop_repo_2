namespace RecipeApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Välkommen till receptsamlingen!");

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Visa alla recept");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj: ");
            int choice = int.Parse(Console.ReadLine() ?? "");

            if (choice == 1)
            {
                Console.WriteLine("Det finns inga recept än.");
            }
            else if (choice == 2)
            {
                running = false;
            }
            else
            {
                Console.WriteLine("Det valet finns inte.");
            }
        }
    }
}
