namespace MathOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
                // Declare variables
                int num1, num2;

                // Accept input from user
                Console.Write("Enter the first integer: ");
                num1 = int.Parse(Console.ReadLine());

                Console.Write("Enter the second integer: ");
                num2 = int.Parse(Console.ReadLine());

                // Perform calculations
                int sum = num1 + num2;
                int diff = num1 - num2;
                int prod = num1 * num2;
                

                // Check for division by zero
                if (num2 != 0)
                {
                    int quot = num1 / num2;
                    int rem = num1 % num2;
                    Console.WriteLine($"\nResults:\nSum: {sum}\nDifference: {diff}\nProduct: {prod}\nQuotient: {quot}\nRemainder: {rem}");
                }
                else
                {
                    Console.WriteLine($"\nResults:\nSum: {sum}\nDifference: {diff}\nProduct: {prod}\nQuotient: Cannot divide by zero\nRemainder: Cannot divide by zero");
                }

                Console.ReadKey();
            }
        }
    }

