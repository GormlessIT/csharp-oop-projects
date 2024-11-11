using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Text;

public class HeadsTails
{
    public static void Run()
    {
        //Adds epic beep sound functionality to simulate a coin flipping (highly realistic)
        Console.WriteLine("Press enter to flip coin");
        Console.ReadLine();
        Console.Beep();

        //Declares string for which side of the coin will be generated
        string? side = "";

        //Declares rnd variable that uses the Random method
        Random rnd = new Random();
        //Declares range of rng (will generate between 0 and 1)
        int range = 2;
        int coin = rnd.Next(range);
        //Translates 0 to Heads and 1 to Tails using the side variable
        if (coin == 0)
        {
            side = "Heads";
        }
        else if (coin == 1)
        {
            side = "Tails";
        }

        //Declares string for user input translation of 0 or 1 into either Heads or Tails
        string? guessAsString = "";

        while (true)
        {
            //Displays instruction to user and converts input into int
            Console.WriteLine("Heads or Tails?\n0 = Heads\t 1 = Tails");
            string? input = Console.ReadLine();
            int guess = Convert.ToInt32(input);

            //Translation of int into string, 0 = Heads, 1 = Tails, anything else = BadInput
            if (guess == 0)
            {
                Console.WriteLine("\nYou guessed Heads\n");
                guessAsString = "Heads";
            }

            else if (guess == 1)
            {
                Console.WriteLine("\nYou guessed Tails\n");
                guessAsString = "Tails";
            }

            else
            {
                Console.WriteLine("\nIncorrect input\n");
                guessAsString = "BadInput";
            }

            //Matches translated guess to the translated rng
            if (guessAsString == side)
            {
                Console.WriteLine("You win! It was {0} indeed!", side);
                break;
            }

            //Does nothing and does not break the while loop, so goes back to displaying instructions
            else if (guessAsString == "BadInput") {}

            //Initially, the logic here was (guessAsString != side), but that incorrectly translated a bad input into losing the game
            //Instead, allowing the win condition and bad input conditions to run first, THEN saying anything else is a loss correctly reflects the nature of the game
            else
            {
                Console.WriteLine("You lost :(\nIt was actually {0}", side);
                break;
            }
        }
    }
}