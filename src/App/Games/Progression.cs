namespace App;

public class Progression
{
    private static readonly Random _random = new();
    private static string? _correctAnswer;

    private const int MinRandomProgressionLength = 5;
    private const int MaxRandomProgressionLength = 10;

    public static string GameDescription
    {
        get => "What number is missing in the progression?";
    }

    public static string? CorrectAnswer
    {
        get => _correctAnswer;
    }

    public static string GenerateQuestion()
    {
        int progressionLength = GetValue(
            _random,
            MinRandomProgressionLength,
            MaxRandomProgressionLength + 1
        );
        int missingValueIndex = GetValue(_random, 0, progressionLength);
        int[] progression = GenerateProgression(_random, progressionLength);

        _correctAnswer = BuildCorrectAnswer(progression, missingValueIndex);

        string question = GenerateQuestion(progression, missingValueIndex);

        return question;
    }

    private static int GetValue(Random random, int minRandomValue, int maxRandomValue) =>
        random.Next(minRandomValue, maxRandomValue);

    private static int[] GenerateProgression(Random random, int progressionLength)
    {
        int minRandomValue = 1;
        int maxStartValue = 20;
        int maxStep = 10;
        int startValue = GetValue(random, minRandomValue, maxStartValue);
        int step = GetValue(random, minRandomValue, maxStep);

        int[] progression = new int[progressionLength];
        for (int index = 0; index < progressionLength; index++)
        {
            progression[index] = startValue + index * step;
        }

        return progression;
    }

    private static string GenerateQuestion(int[] progression, int missingValueIndex)
    {
        if (missingValueIndex >= progression.Length)
        {
            throw new InvalidOperationException(
                $"Missing value index {missingValueIndex} out of bounds {progression.Length}"
            );
        }

        string[] progressionStr = progression.Select(x => x.ToString()).ToArray();
        progressionStr[missingValueIndex] = "..";

        return string.Join(' ', progressionStr);
    }

    private static string BuildCorrectAnswer(int[] progression, int missingValueIndex)
    {
        int missingValue = progression[missingValueIndex];
        return missingValue.ToString();
    }
}
