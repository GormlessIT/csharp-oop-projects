using System.Runtime.CompilerServices;

public class Menu
{
    public static void Main(string[] args)
    {
        int timesplayedHigherLower = 0;
        int timesplayedHeadsTails = 0;
        int totalPlayed = 0;

        while (true)
        {
            Console.WriteLine("\nChoose a game to play:\n1 - \tHigher or Lower\n2 - \tHeads or Tails\n0 to exit");
            //After first game is played, displays play counters
            if (totalPlayed > 0)
            {
                Console.WriteLine("\nTimes played Higher or Lower: {0}\nTimes played Heads or Tails: {1}\nTotal games played: {2}\n", timesplayedHigherLower, timesplayedHeadsTails, totalPlayed);
            }
            string? input = Console.ReadLine();
            int choice = Convert.ToInt32(input);

            if (choice == 0)
            {
                Console.WriteLine("\nGoodbye\n");
                break;
            }
            else if (choice == 1)
            {
                HigherLower.Run();
                timesplayedHigherLower = timesplayedHigherLower + 1;
            }

            else if (choice == 2)
            {
                HeadsTails.Run();
                timesplayedHeadsTails = timesplayedHeadsTails + 1;
            }

            else
            {
                Console.WriteLine("\nIncorrect Input\n");
            }

            totalPlayed = timesplayedHigherLower + timesplayedHeadsTails;
        }
    }
}