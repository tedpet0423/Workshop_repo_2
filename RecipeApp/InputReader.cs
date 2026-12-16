namespace RecipeApp;

public class InputReader
{
    public string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? "").Trim();
            if (text != "")
            {
                return text;
            }
            Console.WriteLine("Fältet får inte vara tomt. Försök igen.");
        }
    }

    public int ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int number) && number > 0)
            {
                return number;
            }
            Console.WriteLine("Skriv ett heltal som är större än noll.");
        }
    }
}
