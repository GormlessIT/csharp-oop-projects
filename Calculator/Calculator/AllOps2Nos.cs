//This calculator can use any operation (+, -, *, /) but can only handle 2 numbers

public class AllOps2Nos
{
    public static void Run()
    {
        Console.WriteLine("Welcome to Oli's 'Epic Calculator'\nDISCLAIMER: There is nothing epic about this calculator, it is just a calculator\n");

        double Number1 = 0.0;
        double Number2 = 0.0;
        double Answer = 0.0;

        Console.Write("Please enter your first number: ");
        string? input1 = Console.ReadLine();
        Number1 = Convert.ToDouble(input1);

        Console.Write("Now enter your second number: ");
        string? input2 = Console.ReadLine();
        Number2 = Convert.ToDouble(input2);

        Console.WriteLine("\nChoose what you want to do with your numbers by typing the corresponding symbol:\n+ = Add\n- = Subtract\n* = Multiply\n/ = Divide\n");
        string? OperationInput = Console.ReadLine();

        if (OperationInput == "+")
        {
            Answer = Number1 + Number2;
            Console.WriteLine("\nThe result of your calculation is: " + Answer);
        }
        else if (OperationInput == "-")
        {
            Answer = Number1 - Number2;
            Console.WriteLine("\nThe result of your calculation is: " + Answer);
        }
        else if (OperationInput == "*")
        {
            Answer = Number1 * Number2;
            Console.WriteLine("\nThe result of your calculation is: " + Answer);
        }
        else if (OperationInput == "/")
        {
            Answer = Number1 / Number2;
            Console.WriteLine("\nThe result of your calculation is: " + Answer);
        }
    }
}