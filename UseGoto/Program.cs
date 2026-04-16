namespace UseGoto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input;

            // Label to jump back to
        MenuStart:

            Console.Clear();
            Console.WriteLine("--- Menu ---");
            Console.WriteLine("1. Option One");
            Console.WriteLine("2. Option Two");
            Console.WriteLine("3. Option Three");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");

            input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine("Option 1 selected.");
                Console.ReadKey();
                goto MenuStart; // Jumps back
            }
            else if (input == "2")
            {
                Console.WriteLine("Option 2 selected.");
                Console.ReadKey();
                goto MenuStart; // Jumps back
            }
            else if (input == "3")
            {
                Console.WriteLine("Option 3 selected.");
                Console.ReadKey();
                goto MenuStart; // Jumps back
            }
            else if (input == "0")
            {
                Console.WriteLine("Exiting program...");
            }
            else
            {
                Console.WriteLine("Invalid option. Press any key to try again.");
                Console.ReadKey();
                goto MenuStart; // Jumps back
            }
        }
    }
}
