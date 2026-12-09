namespace App;

public class GCD
{
    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        int minRandomGcd = 2;
        int maxRandomGcd = 10;
        int maxRandomValue = 100;

        Random random = new();

        Console.WriteLine("Find the greatest common divisor of given numbers.");

        for (int level = 0; level < Engine.GetMaxNumberOfRounds(); level++)
        {
            int number1 = GetValue(random, 0, maxRandomValue);
            int gcd = GetValue(random, minRandomGcd, maxRandomGcd);
            int number2 = number1 * gcd;

            string question = $"{number1} {number2}";
            Engine.PrintQuestion(question);

            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswer(gcd);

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

    private static string GetCorrectAnswer(int gcd)
    {
        return gcd.ToString();
    }
}
