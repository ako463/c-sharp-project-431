namespace App;

public class Progression
{
    private const int MinRandomProgressionLength = 5;
    private const int MaxRandomProgressionLength = 10;
    private const string GameDescription = "What number is missing in the progression?";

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
            int progressionLength = random.Next(
                MinRandomProgressionLength,
                MaxRandomProgressionLength + 1
            );
            int missingValueIndex = random.Next(0, progressionLength);
            int[] progression = GenerateProgression(random, progressionLength);

            string question = GenerateQuestion(progression, missingValueIndex);
            string answer = BuildCorrectAnswer(progression, missingValueIndex);

            rounds[round, 0] = question;
            rounds[round, 1] = answer;
        }

        return rounds;
    }

    private static int[] GenerateProgression(Random random, int progressionLength)
    {
        int minRandomValue = 1;
        int maxStartValue = 20;
        int maxStep = 10;
        int startValue = random.Next(minRandomValue, maxStartValue);
        int step = random.Next(minRandomValue, maxStep);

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
