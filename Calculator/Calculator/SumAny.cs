using System.Numerics;
using System.Security.Cryptography.X509Certificates;

//This calculator adds any user-specified amount of numbers
public class SumAny
{
    public static void Run()
    {
        Console.WriteLine("Welcome to Oli's 'Epic Calculator'\nDISCLAIMER: There is nothing epic about this calculator, it is just a calculator\n");

        int NoOfNos = 2;

        Console.WriteLine("How many numbers are in your calculation? ");
        string? NoOfNosInput = Console.ReadLine();
        NoOfNos = Convert.ToInt32(NoOfNosInput);
        double[] CalcNumbers = new double[NoOfNos];
        
        Console.WriteLine("Please enter all " + NoOfNos + " numbers included in your calculation");
        for (int i = 0; i < NoOfNos;)
        {
            string? CalcInput = Console.ReadLine();
            Console.Beep();
            CalcNumbers[i] = Convert.ToDouble(CalcInput);

            double answer = CalcNumbers.Sum();

            Console.WriteLine("= " + answer);

            i++;
        }
    }
}
