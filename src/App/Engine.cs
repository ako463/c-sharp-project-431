namespace App;

public class Engine
{
    public static void Greet()
    {
        Console.WriteLine("\nWelcome to the Brain Games!");
    }

    public static string? AskForName()
    {
        Console.Write("May I have your name? ");

        string? name = Console.ReadLine();

        Console.WriteLine($"Hello, {name}!");

        return name;
    }

    public static int GetMaxNumberOfRounds() => 3;

    public static void PrintQuestion(string question) => Console.WriteLine($"Question: {question}");

    public static string? GetAnswer()
    {
        Console.Write($"Your answer: ");

        return Console.ReadLine();
    }

    public static void PrintCorrectAnswer() => Console.WriteLine("Correct!");

    public static void PrintWrontAnswer(string? answer, string correctAnswer, string? playerName) 
        => Console.WriteLine(
                    $"'{answer}' is the wrong answer ;(. The correct answer was '{correctAnswer}'.\nLet's try again, {playerName}!"
                );

    public static void PrintCongratulations(string? playerName) => Console.WriteLine($"Congratulations, {playerName}!");

    public static void Play()
    {
        Greet();
        string? playerName = AskForName();

        int maxNumberOfLevels = 3;
        int maxRandomValue = 1000;

        Random random = new();

        Console.WriteLine("Answer 'yes' if the number is even, otherwise answer 'no'.");

        for (int level = 0; level < maxNumberOfLevels; level++)
        {
            int number = random.Next(maxRandomValue);

            Console.WriteLine($"Question: {number}");
            Console.Write($"Your answer: ");

            string? answer = Console.ReadLine();
            string correctAnswer = GetCorrectAnswerForEven(number);

            if (answer == correctAnswer)
            {
                Console.WriteLine("Correct!");
            }
            else
            {
                Console.WriteLine(
                    $"'{answer}' is the wrong answer ;(. The correct answer was '{correctAnswer}'.\nLet's try again, {playerName}!"
                );

                return;
            }
        }

        Console.WriteLine($"Congratulations, {playerName}!");
    }

    private static string GetCorrectAnswerForEven(int number)
    {
        return number % 2 == 0 ? "yes" : "no";
    }
}
