using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleSorting
{
    public class SelectionSort : Sorter
    {
        public override void Sort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < array.Length; j++)
                    if (array[j] < array[min]) min = j;
                (array[i], array[min]) = (array[min], array[i]);
            }
        }
    }
}