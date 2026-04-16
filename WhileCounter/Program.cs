namespace WhileCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int counter = 10;

            // Condition checks if counter is still within desired range
            while (counter >= 1)
            {
                // Requirement: Print value before the break check
                Console.WriteLine(counter);

                // Requirement: If counter hits 5, break out early
                if (counter == 5)
                {
                    break;
                }

                // Decrement to continue the countdown
                counter--;
            }
        }
    }
}
