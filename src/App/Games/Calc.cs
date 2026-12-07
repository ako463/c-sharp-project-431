namespace App;

public class Calc
{
    public static void Greet()
    {
        Console.WriteLine("\nWelcome to the Brain Games!");
    }

    public static string? AskForName()
    {
        Console.Write("May I have your name? ");

        string? name = Console.ReadLine();

        Console.WriteLine($"Hello, {name}!");

        return name;
    }

    public static void Play()
    {
        Greet();
        string? playerName = AskForName();

        int maxNumberOfLevels = 3;
        int maxRandomValue = 100;

        Random random = new();

        Console.WriteLine("What is the result of the expression?");

        for (int level = 0; level < maxNumberOfLevels; level++)
        {
            int number1 = GetValue(random, maxRandomValue);
            int number2 = GetValue(random, maxRandomValue);
            char sign = GetSign(random, maxRandomValue);

            Console.WriteLine($"Question: {number1} {sign} {number2}");
            Console.Write($"Your answer: ");

            string? answer = Console.ReadLine();
            string correctAnswer = GetCorrectAnswer(number1, number2, sign);

            if (answer == correctAnswer)
            {
                Console.WriteLine("Correct!");
            }
            else
            {
                Console.WriteLine(
                    $"'{answer}' is the wrong answer ;(. The correct answer was '{correctAnswer}'.\nLet's try again, {playerName}!"
                );

                return;
            }
        }

        Console.WriteLine($"Congratulations, {playerName}!");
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
            _ => throw new ArgumentOutOfRangeException(nameof(value), $"Not expected sign value: {value}"),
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
