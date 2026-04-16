namespace Calculator
{
    internal class Program
    {
 
        static void Main()
        {
            // Read input and use null-coalescing operator (??) for default values
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter an operator (+, -, *, /): ");
            // Reads first character of input or defaults to '+' if null/empty
            char op = (Console.ReadLine() ?? "+")[0];

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine() ?? "0");

            double result = 0;

            // Perform calculation based on the operator
            switch (op)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    // Nested if to handle division by zero
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Invalid operator.");
                    return;
            }

            Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
        }
    }


}
