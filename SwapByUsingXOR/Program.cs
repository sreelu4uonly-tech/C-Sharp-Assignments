namespace SwapByUsingXOR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 5;
            int b = 10;

          
            Console.WriteLine($"Before Swap a: {a}, b: {b}"); 
            // XOR Swap Algorithm
            a = a ^ b; // a now holds the combination of both values
            b = a ^ b; // b becomes original a
            a = a ^ b; // a becomes original b
            
            Console.WriteLine($"After Swap a: {a}, b: {b}"); // Output: a: 10, b: 5
        }
    }
}
