namespace App;

public class GCD
{
    private static readonly Random _random = new();
    private static string? _correctAnswer;

    private const int MinRandomValue = 0;
    private const int MaxRandomValue = 100;

    public static string GameDescription
    {
        get => "Find the greatest common divisor of given numbers.";
    }

    public static string? CorrectAnswer
    {
        get => _correctAnswer;
    }

    public static string GenerateQuestion()
    {
        int number1 = GetValue(_random, MinRandomValue, MaxRandomValue);
        int number2 = GetValue(_random, MinRandomValue, MaxRandomValue);

        _correctAnswer = BuildCorrectAnswer(number1, number2);

        string question = $"{number1} {number2}";

        return question;
    }

    private static int GetValue(Random random, int minRandomValue, int maxRandomValue) =>
        random.Next(minRandomValue, maxRandomValue);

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
