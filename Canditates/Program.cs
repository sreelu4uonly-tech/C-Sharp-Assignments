namespace Canditates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int candidate = 2; ; candidate++)
            {
                bool isPrime = true;

                // Inner loop: Test divisibility by all numbers from 2 up to sqrt(candidate)
                // Using j * j <= candidate is a common optimization for prime testing
                for (int j = 2; j * j <= candidate; j++)
                {
                    if (candidate % j == 0)
                    {
                        isPrime = false;
                        break; // Break inner loop when a factor is found
                    }
                }

                // Once identified, check if it meets the "greater than 50" condition
                if (isPrime && candidate > 50)
                {
                    Console.WriteLine($"The first prime number greater than 50 is: {candidate}");
                    break; // Break outer loop once the specific prime is identified
                }
            }
        }
    }
}
