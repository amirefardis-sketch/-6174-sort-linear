using System;
using KaprekarRoutine.Core;

namespace KaprekarRoutine.Algorithms
{
    public class KaprekarTester : KaprekarBase
    {
        public void TestNumber(int number)
        {
            if (AllDigitsSame(number))
            {
                Console.WriteLine($"{number}: All digits same → No result");
                return;
            }

            int steps = 0;
            int original = number;

            Console.Write($"{original}: ");

            while (number != 6174)
            {
                int desc = DescendingDigits(number);
                int asc = AscendingDigits(number);
                number = desc - asc;
                steps++;

                if (steps <= 5)
                    Console.Write($"{number} ");
            }

            if (steps > 5)
                Console.Write($"... (reached in {steps} steps)");

            Console.WriteLine();
        }
    }
}