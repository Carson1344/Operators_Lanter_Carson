namespace Operators_Lanter_Carson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Numbers for the C#
             int num1 = 10;
             int num2 = 3;


        //Operators
        int sum = num1 + num2;
        int difference = num1 - num2;
        int product = num1 * num2;
        int quotient = num1 / num2;
        int remainder = num1 % num2;
        //Comparison operators
        bool isNum1Greater = (num1 > num2);
         //output results 
            Console.WriteLine("Number 1: " + num1);
            Console.WriteLine("Number 2: " + num2);
            Console.WriteLine();
        //Display results
            Console.WriteLine("Addition: " + sum);
            Console.WriteLine("Subtraction: " + difference);
            Console.WriteLine("Multiplication: " + product); 
            Console.WriteLine("Division: " + quotient);
            Console.WriteLine("Remainder: " + remainder);
            Console.WriteLine();
            //Display camparison
            Console.WriteLine("Is " + num1 + " greater than " + num2 + "? " + isNum1Greater);

        }

       

    }
}
