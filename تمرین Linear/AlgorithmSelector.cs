using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SimpleSearch
{
    public class AlgorithmSelector
    {
        public Searcher GetSearcherFromUser()
        {
            Console.WriteLine("Choose search algorithm: linear / binary");
            string choice = Console.ReadLine()?.ToLower();

            switch (choice)
            {
                case "linear":
                    return new LinearSearch();
                case "binary":
                    return new BinarySearch();
                default:
                    Console.WriteLine("Invalid choice, defaulting to LinearSearch.");
                    return new LinearSearch();
            }
        }
    }
}