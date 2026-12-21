namespace App;

public class Even
{
    private const int MaxRandomValue = 1000;

    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        Random random = new();

        Console.WriteLine("Answer 'yes' if the number is even, otherwise answer 'no'.");

        for (int round = 0; round < Engine.MaxNumberOfRounds; round++)
        {
            int number = random.Next(MaxRandomValue);

            Engine.PrintQuestion(number.ToString());

            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswer(number);

            if (!Engine.IsCorrectAnswer(answer, correctAnswer, playerName))
            {
                return;
            }
        }

        Engine.PrintCongratulations(playerName);
    }

    private static string GetCorrectAnswer(int number)
    {
        return number % 2 == 0 ? "yes" : "no";
    }
}
