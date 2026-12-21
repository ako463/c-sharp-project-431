namespace App;

public class GCD
{
    private const int MinRandomValue = 0;
    private const int MaxRandomValue = 100;

    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        Random random = new();

        Console.WriteLine("Find the greatest common divisor of given numbers.");

        for (int round = 0; round < Engine.MaxNumberOfRounds; round++)
        {
            int number1 = GetValue(random, MinRandomValue, MaxRandomValue);
            int number2 = GetValue(random, MinRandomValue, MaxRandomValue);

            string question = $"{number1} {number2}";
            Engine.PrintQuestion(question);

            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswer(number1, number2);

            if (!Engine.IsCorrectAnswer(answer, correctAnswer, playerName))
            {
                return;
            }
        }

        Engine.PrintCongratulations(playerName);
    }

    private static int GetValue(Random random, int minRandomValue, int maxRandomValue) =>
        random.Next(minRandomValue, maxRandomValue);

    private static string GetCorrectAnswer(int number1, int number2)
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
