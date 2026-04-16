namespace PrintWithContinue
{
    internal class Program
    {
        static void Main(string[] args)
        {

            for (int i = 1; i <= 20; i++)
            {
                // Check if the number is a multiple of 3
                if (i % 3 == 0)
                {
                    continue; // Skip the rest of the loop for this iteration
                }

                // Print the number followed by a space
                Console.Write(i + " ");
            }
        }
    }
}
