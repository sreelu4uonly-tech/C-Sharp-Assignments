namespace StudentResult
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Marks: ");

            
            int Marks = int.Parse(Console.ReadLine());

            if (Marks < 0 || Marks > 100)
            {
                Console.WriteLine("Error: Entered Invalid Marks");
                return;
            }
            if (Marks < 50)
            {
                Console.WriteLine("Fail");
            }
            //else if(Marks >= 50 && Marks < 60)
            //{
            //    Console.WriteLine("D Grade");
            //}
            //else if(Marks >= 60 && Marks < 70)
            //{
            //    Console.WriteLine("C Grade");
            //}
            //else if(Marks >= 70 && Marks < 80)
            //{
            //    Console.WriteLine("B Grade");
            //}
            //else if(Marks >= 80 && Marks < 90)
            //{
            //    Console.WriteLine("A Grade");
            //}
            //else if  (Marks > 90)
            //{
            //    Console.WriteLine("A+ Grade");
            //}
            else
            {
                Console.WriteLine("Pass");
            }
        }
    }
}
