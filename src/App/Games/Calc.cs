namespace App;

public class Calc
{
    public static void Play()
    {
        Engine.Greet();
        string? playerName = Engine.AskForName();

        int maxRandomValue = 100;

        Random random = new();

        Console.WriteLine("What is the result of the expression?");

        for (int level = 0; level < Engine.GetMaxNumberOfRounds(); level++)
        {
            int number1 = GetValue(random, maxRandomValue);
            int number2 = GetValue(random, maxRandomValue);
            char sign = GetSign(random, maxRandomValue);

            string question = $"{number1} {sign} {number2}";
            Engine.PrintQuestion(question);

            string? answer = Engine.GetAnswer();
            string correctAnswer = GetCorrectAnswer(number1, number2, sign);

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

    private static string GetCorrectAnswer(int number1, int number2, char sign)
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
