namespace App;

public class Calc
{
    private const int MaxRandomValue = 100;
    private const string GameDescription = "What is the result of the expression?";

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
            int number1 = random.Next(MaxRandomValue);
            int number2 = random.Next(MaxRandomValue);      
            
            int signSelection = random.Next(MaxRandomValue);
            char sign = GetSign(signSelection);

            string question = $"{number1} {sign} {number2}";
            string answer = BuildCorrectAnswer(number1, number2, sign);
            
            rounds[round, 0] = question;
            rounds[round, 1] = answer;
        }

        return rounds;
    }

    private static char GetSign(int signSelectionValue)
    {
        int numberOfSigns = 3;
        int value = signSelectionValue % numberOfSigns;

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
