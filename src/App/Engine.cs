namespace App;

public class Engine
{
    public static void Greet()
    {
        Console.WriteLine();
        Console.WriteLine("Welcome to the Brain Games!");
    }

    public static string? AskForName()
    {
        Console.Write("May I have your name? ");

        string? name = Console.ReadLine();

        Console.WriteLine($"Hello, {name}!");

        return name;
    }

    public static int MaxNumberOfRounds { get => 3; }

    public static void PrintQuestion(string question) => Console.WriteLine($"Question: {question}");

    public static string? GetAnswer()
    {
        Console.Write($"Your answer: ");

        return Console.ReadLine();
    }

    public static bool IsCorrectAnswer(string? answer, string correctAnswer, string? playerName)
    {
        if (answer == correctAnswer)
        {
            PrintCorrectAnswer();

            return true;
        }
        else
        {
            PrintWrongAnswer(answer, correctAnswer, playerName);

            return false;
        }
    }

    private static void PrintCorrectAnswer() => Console.WriteLine("Correct!");

    private static void PrintWrongAnswer(
        string? answer,
        string correctAnswer,
        string? playerName
    )
    {
        Console.WriteLine($"'{answer}' is the wrong answer ;(. The correct answer was '{correctAnswer}'.");
        Console.Write("Let's try again, {playerName}!");
    }

    public static void PrintCongratulations(string? playerName) =>
        Console.WriteLine($"Congratulations, {playerName}!");
}
