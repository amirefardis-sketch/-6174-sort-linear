// tamrine sort
// Amir Malmir


using System;

namespace SimpleSorting
{
    class Program
    {
        static void Main()
        {
            int[] numbers = new int[20];
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rnd.Next(1, 100);

            Sorter sorter = new BubbleSort(); 
            sorter.Sort(numbers);
            sorter.Print(numbers);
        }
    }
}