namespace App;

public class Engine
{
    public static int MaxNumberOfRounds
    {
        get => 3;
    }

    public static void Run(string description, string[,] rounds)
    {
        Greet();
        string? playerName = AskForName();

        Console.WriteLine(description);

        for (int round = 0; round < rounds.GetLength(0); round++)
        {
            string question = rounds[round, 0];
            string correctAnswer = rounds[round, 1];

            PrintQuestion(question);

            string? answer = GetAnswer();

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

    private static void PrintQuestion(string question) =>
        Console.WriteLine($"Question: {question}");

    private static string? GetAnswer()
    {
        Console.Write($"Your answer: ");

        return Console.ReadLine();
    }

    private static void PrintCorrectAnswer() => Console.WriteLine("Correct!");

    private static void PrintWrongAnswer(string? answer, string? correctAnswer, string? playerName)
    {
        Console.WriteLine(
            $"'{answer}' is the wrong answer ;(. The correct answer was '{correctAnswer}'."
        );
        Console.WriteLine($"Let's try again, {playerName}!");
    }

    private static void PrintCongratulations(string? playerName) =>
        Console.WriteLine($"Congratulations, {playerName}!");
}
