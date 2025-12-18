// tamrine Linear
// Amir Malmir


using System;

namespace SimpleSearch
{
    class Program
    {
        static void Main()
        {
            int[] numbers = new int[100];
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rnd.Next(1, 200);

            Console.WriteLine("Enter a number to search:");
            int target = int.Parse(Console.ReadLine());

            AlgorithmSelector selector = new AlgorithmSelector();
            Searcher searcher = selector.GetSearcherFromUser();

            int index = searcher.Search(numbers, target);
            searcher.PrintResult(index, target);
        }
    }
}