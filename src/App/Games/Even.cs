namespace App;

public class Even
{
    private static readonly Random _random = new();
    private static string? _correctAnswer;

    private const int MaxRandomValue = 1000;

    public static string GameDescription
    {
        get => "Answer 'yes' if the number is even, otherwise answer 'no'.";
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
        return number % 2 == 0 ? "yes" : "no";
    }
}
