namespace BankOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal balance = 50000.00m; // Initial balance
            string choice;
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1 - Check Balance");
                Console.WriteLine("2 - Deposit");
                Console.WriteLine("3 - Withdraw");
                Console.WriteLine("4 - Exit");
                Console.Write("Select an option: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Current Balance: ${balance:F2}");
                        break;
                    case "2":
                        Console.Write("Enter deposit amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount) && depositAmount > 0)
                        {
                            balance += depositAmount;
                            Console.WriteLine($"Deposited: ${depositAmount:F2}. New Balance: ${balance:F2}");
                        }
                        else Console.WriteLine("Invalid deposit amount.");
                        break;
                    case "3":
                        Console.Write("Enter withdrawal amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount) && withdrawAmount > 0)
                        {
                            // Ternary operator for checking funds
                            string message = (withdrawAmount <= balance) ? "Sufficient funds." : "Insufficient funds.";
                            Console.WriteLine(message);

                            if (message == "Sufficient funds.")
                            {
                                balance -= withdrawAmount;
                                Console.WriteLine($"Withdrawn: ${withdrawAmount:F2}. New Balance: ${balance:F2}");
                            }
                        }
                        else Console.WriteLine("Invalid withdrawal amount.");
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("Thank you for using the Bank!");
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }
    }
}


