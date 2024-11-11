public class CalcTest
{
    public static void Run()
    {
        Console.WriteLine("Welcome to Oli's 'Epic Calculator'\nDISCLAIMER: There is nothing epic about this calculator, it is just a calculator\n");

        bool FinishCalculation = false;

        Console.WriteLine("How many numbers are in your calculation? ");

        //Here, the user declares how many numbers will be used in the calculation
        //The default is set to 2 (which in practice means nothing but is just for my understanding)
        //The user input is stored in a variable (NoOfNos), this variable then defines the amount of values the array expects
        //Arrays are declared with []. new double[] declares how many numbers the array will have, in this case, defined by the variable
        int NoOfNos = 2;
        string? NoOfNosInput = Console.ReadLine();
        NoOfNos = Convert.ToInt32(NoOfNosInput);
        double[] UserNumber = new double[NoOfNos];
        
        Console.WriteLine("Please enter all " + NoOfNos + " numbers included in your calculation (Enter '=' to finish the calcuation)");
        while (FinishCalculation == false)
        {
            for (int i = 0; i < NoOfNos;)
            {
                string? CalcInput = Console.ReadLine();
                Console.Beep();

                if (CalcInput == "=")
                {
                    FinishCalculation = true;
                    double answer = UserNumber[0] + UserNumber[1] + UserNumber[2];
                    Console.WriteLine("Your result is: " + answer);
                }

                else
                {
                    for (int j = 0; j < NoOfNos;)
                    {
                        UserNumber[j] = Convert.ToDouble(CalcInput);
                        j++;
                    }
                }
                i++;
            }

           
        }

    }
}