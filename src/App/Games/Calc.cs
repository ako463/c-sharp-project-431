namespace App;

public class Calc
{
    private static readonly Random _random = new();
    private static string? _correctAnswer;

    private const int MaxRandomValue = 100;

    public static string GameDescription
    {
        get => "What is the result of the expression?";
    }

    public static string? CorrectAnswer
    {
        get => _correctAnswer;
    }

    public static string GenerateQuestion()
    {
        int number1 = GetValue(_random, MaxRandomValue);
        int number2 = GetValue(_random, MaxRandomValue);
        char sign = GetSign(_random, MaxRandomValue);

        _correctAnswer = BuildCorrectAnswer(number1, number2, sign);

        string question = $"{number1} {sign} {number2}";

        return question;
    }

    private static int GetValue(Random random, int maxRandomValue) => random.Next(maxRandomValue);

    private static char GetSign(Random random, int maxRandomValue)
    {
        int numberOfSigns = 3;
        int value = random.Next(maxRandomValue) % numberOfSigns;

        return value switch
        {
            0 => '+',
            1 => '-',
            2 => '*',
            _ => throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Not expected sign value: {value}"
            ),
        };
    }

    private static string BuildCorrectAnswer(int number1, int number2, char sign)
    {
        int returnValue = sign switch
        {
            '+' => number1 + number2,
            '-' => number1 - number2,
            '*' => number1 * number2,
            _ => throw new ArgumentOutOfRangeException(nameof(sign), $"Not expected sign: {sign}"),
        };

        return returnValue.ToString();
    }
}
