namespace NumberGuessingGame;

public static class Program
{
    private const int MaxChances = 8;
    private static readonly Range _range = new(1, 100);

    private static void Main()
    {
        Console.WriteLine("Welcome to the Number Guessing Game!");
        Console.WriteLine($"You have {MaxChances} attempts to guess the correct number.");
        Random random = Random.Shared;
        int rangeStart = _range.Start.Value;
        int rangeEnd = _range.End.Value;
        Console.WriteLine($"I'm thinking of a number between {rangeStart} and {rangeEnd}.");
        int correctNumber = random.Next(rangeStart, rangeEnd + 1);
        for (int i = 0; i < MaxChances; i++)
        {
            Console.Write("Enter your guess: ");
            string userInput = Console.ReadLine() ?? string.Empty;
            try
            {
                int currentAnswer = Convert.ToInt32(userInput);
                if (currentAnswer < rangeStart || currentAnswer > rangeEnd)
                {
                    Console.WriteLine($"That number is out of range ({rangeStart}-{rangeEnd}). Try again.");
                }
                else if (currentAnswer == correctNumber)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Congratulations, you guessed it! The number was {currentAnswer}.");
                    Console.ResetColor();
                    break;
                }
                else if (currentAnswer > correctNumber)
                    Console.WriteLine("{0} is too high.", currentAnswer);

                else if (currentAnswer < correctNumber)
                    Console.WriteLine("{0} is too low.", currentAnswer);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid input ({ex.Message}). Please enter a whole number between {rangeStart} and {rangeEnd}.");
                continue;
            }
        }
        Console.WriteLine($"The correct number was {correctNumber}. Press any key to exit.");
        _ = Console.ReadKey();
    }
}