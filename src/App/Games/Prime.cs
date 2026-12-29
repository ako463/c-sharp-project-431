namespace App;

public class Prime
{
    private const int MaxRandomValue = 100;
    private const string GameDescription =
        "Answer 'yes' if given number is prime. Otherwise answer 'no'.";

    public static void Play()
    {
        string[,] rounds = GenerateRounds();

        Engine.Run(GameDescription, rounds);
    }

    private static string[,] GenerateRounds()
    {
        Random random = new();

        string[,] rounds = new string[Engine.MaxNumberOfRounds, 2];

        for (int round = 0; round < Engine.MaxNumberOfRounds; round++)
        {
            int number = random.Next(MaxRandomValue);

            string question = $"{number}";
            var answer = BuildCorrectAnswer(number);

            rounds[round, 0] = question;
            rounds[round, 1] = answer;
        }

        return rounds;
    }

    private static string BuildCorrectAnswer(int number)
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
