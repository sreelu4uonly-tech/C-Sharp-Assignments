namespace TriangleClassification
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1. Accept three side lengths
            Console.Write("Enter side 1: ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Side 1: {a}");

            Console.Write("Enter side 2: ");
            double b = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Side 2: {b}");

            Console.Write("Enter side 3: ");
            double c = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Side 3: {c}");

            // 2. Check validity: Sum of any two sides must be > third side
            bool isValid = (a + b > c) && (a + c > b) && (b + c > a);
            Console.WriteLine($"Valid Triangle: {isValid}");

            if (isValid)
            {
                // 3. Classify the triangle
                if (a == b && b == c)
                {
                    Console.WriteLine("Classification: Equilateral");
                }
                else if (a == b || b == c || a == c)
                {
                    Console.WriteLine("Classification: Isosceles");
                }
                else
                {
                    Console.WriteLine("Classification: Scalene");
                }
            }
            else
            {
                Console.WriteLine("Result: Not a valid triangle.");
            }
        }
    }
}
