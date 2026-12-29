namespace App;

public class Even
{
    private const int MaxRandomValue = 1000;
    private const string GameDescription =
        "Answer 'yes' if the number is even, otherwise answer 'no'.";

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
            string answer = BuildCorrectAnswer(number);

            rounds[round, 0] = question;
            rounds[round, 1] = answer;
        }

        return rounds;
    }

    private static string BuildCorrectAnswer(int number)
    {
        return number % 2 == 0 ? "yes" : "no";
    }
}
