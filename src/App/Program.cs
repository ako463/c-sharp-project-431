// See https://aka.ms/new-console-template for more information

using App;

Console.WriteLine("Please enter the game number and press Enter.");
Console.WriteLine("1 - Greet");
Console.WriteLine("2 - Even");
Console.WriteLine("3 - Calc");
Console.WriteLine("4 - GCD");
Console.WriteLine("5 - Progression");
Console.WriteLine("6 - Prime");
Console.WriteLine("0 - Exit");
Console.Write("Your choice: ");

try
{
    string? userInput = Console.ReadLine();

    switch (userInput)
    {
        case "1":
            Cli.Greet();
            break;
        case "2":
            Even.Play();
            break;
        case "3":
            Calc.Play(); 
            break;
        case "4":
            GCD.Play();
            break;
        case "5":
            Progression.Play();
            break;
        case "6":
            Prime.Play();
            break;
        case "0":
        default:
            return;
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
