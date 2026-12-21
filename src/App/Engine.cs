namespace App;

public class Engine
{
    public static int MaxNumberOfRounds { get => 3; }

    public static void Play(string option)
    {
        Greet();
        string? playerName = AskForName();

        Random random = new();

        string gameDescription = GetGameDescription(option);
        Console.WriteLine(gameDescription);

        for (int round = 0; round < MaxNumberOfRounds; round++)
        {            
            string question = GenerateQuestion(option);
            PrintQuestion(question);

            string? answer = GetAnswer();
            string? correctAnswer = GetCorrectAnswer(option);

            if (answer == correctAnswer)
            {
                PrintCorrectAnswer();
            }
            else
            {
                PrintWrongAnswer(answer, correctAnswer, playerName);

                return;
            }
        }

        PrintCongratulations(playerName);
    }

    private static string GetGameDescription(string option)
    {
        return option switch
        {            
            "2" => Even.GameDescription,
            "3" => Calc.GameDescription,
            "4" => GCD.GameDescription,
            "5" => Progression.GameDescription,
            "6" => Prime.GameDescription,
            _ => throw CreateGameOptionError(option),
        };
    }

    private static string GenerateQuestion(string option)
    {
        return option switch
        {
            "2" => Even.GenerateQuestion(),
            "3" => Calc.GenerateQuestion(),
            "4" => GCD.GenerateQuestion(),
            "5" => Progression.GenerateQuestion(),
            "6" => Prime.GenerateQuestion(),
            _ => throw CreateGameOptionError(option),
        };
    }

    private static string? GetCorrectAnswer(string option)
    {
        return option switch
        {
            "2" => Even.CorrectAnswer,
            "3" => Calc.CorrectAnswer,
            "4" => GCD.CorrectAnswer,
            "5" => Progression.CorrectAnswer,
            "6" => Prime.CorrectAnswer,
            _ => throw CreateGameOptionError(option),
        };
    }

    private static Exception CreateGameOptionError(string option) => 
        new ArgumentOutOfRangeException(nameof(option), $"Not expected game option: {option}");

    private static void Greet()
    {
        Console.WriteLine();
        Console.WriteLine("Welcome to the Brain Games!");
    }

    private static string? AskForName()
    {
        Console.Write("May I have your name? ");

        string? name = Console.ReadLine();

        Console.WriteLine($"Hello, {name}!");

        return name;
    }

    private static void PrintQuestion(string question) => Console.WriteLine($"Question: {question}");

    private static string? GetAnswer()
    {
        Console.Write($"Your answer: ");

        return Console.ReadLine();
    }

    private static void PrintCorrectAnswer() => Console.WriteLine("Correct!");

    private static void PrintWrongAnswer(
        string? answer,
        string? correctAnswer,
        string? playerName
    )
    {
        Console.WriteLine($"'{answer}' is the wrong answer ;(. The correct answer was '{correctAnswer}'.");
        Console.Write("Let's try again, {playerName}!");
    }

    private static void PrintCongratulations(string? playerName) =>
        Console.WriteLine($"Congratulations, {playerName}!");
}
