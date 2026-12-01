namespace App;

public class Cli
{
    public static void Greet()
    {
        Console.Write("Welcome to the Brain Games!\nMay I have your name? ");
        
        string? name = Console.ReadLine();
        
        Console.WriteLine($"Hello, {name}!");
    }
}
