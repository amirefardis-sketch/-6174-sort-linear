using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleSorting
{
    public abstract class Sorter
    {
        public abstract void Sort(int[] array);

        public void Print(int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }
}