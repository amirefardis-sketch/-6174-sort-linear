// tamrine 6174
// Amir Malmir


using System;
using KaprekarRoutine.Manager;

namespace KaprekarRoutine
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter first number (1000-9999):");
            int start = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter second number (1000-9999):");
            int end = int.Parse(Console.ReadLine());

            RangeManager manager = new RangeManager();
            manager.ExecuteRange(start, end);
        }
    }
}