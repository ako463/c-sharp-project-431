namespace App;

public class Progression
{
    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        int minRandomProgressionLength = 5;
        int maxRandomProgressionLength = 10;

        Random random = new();

        Console.WriteLine("What number is missing in the progression?");

        for (int level = 0; level < Engine.GetMaxNumberOfRounds(); level++)
        {
            int progressionLength = GetValue(
                random,
                minRandomProgressionLength,
                maxRandomProgressionLength + 1
            );
            int missingValueIndex = GetValue(random, 0, progressionLength);
            int[] progression = GenerateProgression(random, progressionLength);

            string question = GenerateQuestion(progression, missingValueIndex);
            Engine.PrintQuestion(question);

            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswer(progression, missingValueIndex);

            if (answer == correctAnswer)
            {
                Engine.PrintCorrectAnswer();
            }
            else
            {
                Engine.PrintWrontAnswer(answer, correctAnswer, playerName);

                return;
            }
        }

        Engine.PrintCongratulations(playerName);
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
            throw new InvalidOperationException($"Missing value index {missingValueIndex} out of bounds {progression.Length}");
        }

        string[] progressionStr = progression.Select(x => x.ToString()).ToArray();
        progressionStr[missingValueIndex] = "..";

        return string.Join(' ', progressionStr);
    }

    private static string GetCorrectAnswer(int[] progression, int missingValueIndex)
    {
        int missingValue = progression[missingValueIndex];
        return missingValue.ToString();
    }
}
