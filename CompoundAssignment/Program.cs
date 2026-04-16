using System.Collections;

namespace CompoundAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Start with an integer value of 100
            int value = 100;
            Console.WriteLine("Initial Value: " + value);

            // Addition Assignment (+=)
            value += 50; // value = value + 50
            Console.WriteLine("After += 50: " + value);

            // Subtraction Assignment (-=)
            value -= 30; // value = value - 30
            Console.WriteLine("After -= 30: " + value);

            // Multiplication Assignment (*=)
            value *= 2; // value = value * 2
            Console.WriteLine("After *= 2: " + value);

            // Division Assignment (/=)
            value /= 4; // value = value / 4
            Console.WriteLine("After /= 4: " + value);

            // Modulo Assignment (%=)
            value %= 7; // value = value % 7 (returns the remainder)
            Console.WriteLine("After %= 7: " + value);
        }
    }
}
