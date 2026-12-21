namespace App;

public class Prime
{
    private const int MaxRandomValue = 100;

    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        Random random = new();

        Console.WriteLine("Answer 'yes' if given number is prime. Otherwise answer 'no'.");

        for (int round = 0; round < Engine.MaxNumberOfRounds; round++)
        {
            int number = random.Next(MaxRandomValue);
            Engine.PrintQuestion(number.ToString());

            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswer(number);

            if (!Engine.IsCorrectAnswer(answer, correctAnswer, playerName))
            {
                return;
            }
        }

        Engine.PrintCongratulations(playerName);
    }

    private static string GetCorrectAnswer(int number)
    {
        return CheckForPrime(number) ? "yes" : "no";
    }

    private static bool CheckForPrime(int number)
    {
        if (number < 2)
            return false;

        if (number == 2)
            return true;

        if (number % 2 == 0)
            return false;

        int n = (int)Math.Sqrt(number);
        for (int i = 3; i <= n; i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }
}
