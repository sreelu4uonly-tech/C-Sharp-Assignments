namespace DetermineEvenOROddNum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");

            // Read input and convert it to an integer
            if (int.TryParse(Console.ReadLine(), out int num))
            {
                // Check if the remainder is 0 when divided by 2
                if (num % 2 == 0)
                {
                    Console.WriteLine($"{num} is an Even number.");
                }
                else
                {
                    Console.WriteLine($"{num} is an Odd number.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}
