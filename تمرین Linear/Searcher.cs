using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SimpleSearch
{
    public abstract class Searcher
    {
        public abstract int Search(int[] array, int target);

        public void PrintResult(int index, int target)
        {
            if (index == -1)
                Console.WriteLine($"Value {target} not found.");
            else
                Console.WriteLine($"Value {target} found at index {index}.");
        }
    }
}
