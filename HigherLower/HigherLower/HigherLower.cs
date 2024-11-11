using System.Formats.Asn1;
using System.Globalization;

public class HigherLower
{
    public static void Run()
    {
        Random rnd = new Random();
        int range = 0;

        //Defines range of rng (will generate between 0 and range -1)
        Console.WriteLine("Choose difficulty for Higher or Lower\n1 - Easy\n2 - Medium\n3 - Hard\n4 - GOD");
        string? difficultyInput = Console.ReadLine();
        int difficulty = Convert.ToInt32(difficultyInput);
        if (difficulty == 1)
        {
            range = 26;
        }
        else if (difficulty == 2)
        {
            range = 51;
        }
        else if (difficulty == 3)
        {
            range = 101;
        }
        else if (difficulty == 4)
        {
            range = 10001;
        }
        int number = rnd.Next(range);

        Console.WriteLine("A whole number between 0 and {0} has been generated, try and guess it!", range - 1);

        while (true)
        {
            string? guessInput = Console.ReadLine();
            int guess = Convert.ToInt32(guessInput);

            if (guess == number)
            {
                Console.WriteLine("Well Done! You guessed the correct number!");
                break;
            }

            else if (guess > number)
            {
                Console.WriteLine("Lower!");
            }

            else if (guess < number)
            {
                Console.WriteLine("Higher!");
            }

            else
            {
                Console.WriteLine("Incorrect Input, please enter a whole number between 0 and {0}", range - 1);
            }
        }
        Console.WriteLine("Game Over");
    }
}
