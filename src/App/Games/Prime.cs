namespace App;

public class Prime
{
    private static readonly Random _random = new();
    private static string? _correctAnswer;

    private const int MaxRandomValue = 100;

    public static string GameDescription
    {
        get => "Answer 'yes' if given number is prime. Otherwise answer 'no'.";
    }

    public static string? CorrectAnswer
    {
        get => _correctAnswer;
    }

    public static string GenerateQuestion()
    {
        int number = _random.Next(MaxRandomValue);

        _correctAnswer = BuildCorrectAnswer(number);

        string question = $"{number}";

        return question;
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
