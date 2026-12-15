// See https://aka.ms/new-console-template for more information

using App;

Console.Write(
    "Please enter the game number and press Enter.\n"
        + "1 - Greet\n2 - Even\n3 - Calc\n4 - GCD\n5 - Progression\n6 - Prime\n0 - Exit\nYour choice: "
);

try
{
    string? userInput = Console.ReadLine();

    int gameNumber = Convert.ToInt32(userInput);

    switch (gameNumber)
    {
        case 1:
            Cli.Greet();
            break;
        case 2:
            Even.Play();
            break;
        case 3:
            Calc.Play();
            break;
        case 4:
            GCD.Play();
            break;
        case 5:
            Progression.Play();
            break;
        case 6:
            Prime.Play();
            break;
        case 0:
        default:
            return;
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
