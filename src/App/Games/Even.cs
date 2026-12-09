namespace App;

public class Even
{
    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        int maxRandomValue = 1000;

        Random random = new();

        Console.WriteLine("Answer 'yes' if the number is even, otherwise answer 'no'.");

        for (int level = 0; level < Engine.GetMaxNumberOfRounds(); level++)
        {
            int number = random.Next(maxRandomValue);

            Engine.PrintQuestion(number.ToString());
            
            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswerForEven(number);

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

    private static string GetCorrectAnswerForEven(int number)
    {
        return number % 2 == 0 ? "yes" : "no";
    }
}
