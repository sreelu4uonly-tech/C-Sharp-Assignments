namespace StudentPercentage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Percentage: ");


            int Precentage = int.Parse(Console.ReadLine());

            if (Precentage < 0 || Precentage > 100)
            {
                Console.WriteLine("Error: Entered Invalid Percentage");
                return;
            }
            if (Precentage < 50)
            {
                Console.WriteLine("Fail");
            }
            else if (Precentage >= 50 && Precentage < 60)
            {
                Console.WriteLine("D Grade");
            }
            else if (Precentage >= 60 && Precentage < 70)
            {
                Console.WriteLine("C Grade");
            }
            else if (Precentage >= 70 && Precentage < 80)
            {
                Console.WriteLine("B Grade");
            }
            else if (Precentage >= 80 && Precentage < 90)
            {
                Console.WriteLine("A Grade");
            }
            else if (Precentage > 90)
            {
                Console.WriteLine("A+ Grade");
            }

        }
    }
}
