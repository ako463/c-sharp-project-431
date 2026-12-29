namespace App;

public class GCD
{
    private const int MinRandomValue = 0;
    private const int MaxRandomValue = 100;    
    private const string GameDescription = "Find the greatest common divisor of given numbers.";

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
            int number1 = random.Next(MinRandomValue, MaxRandomValue);
            int number2 = random.Next(MinRandomValue, MaxRandomValue);

            string question = $"{number1} {number2}";
            var answer = BuildCorrectAnswer(number1, number2);

            rounds[round, 0] = question;
            rounds[round, 1] = answer;
        }

        return rounds;
    }

    private static string BuildCorrectAnswer(int number1, int number2)
    {
        int gcd = CalculateGcd(number1, number2);

        return gcd.ToString();
    }

    private static int CalculateGcd(int number1, int number2)
    {
        if (number2 == 0)
        {
            return number1;
        }

        while (number2 != 0)
        {
            int temp = number2;
            number2 = number1 % number2;
            number1 = temp;
        }

        return number1;
    }
}
