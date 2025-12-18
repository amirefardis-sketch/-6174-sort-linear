using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleSorting
{
    public class MergeSort : Sorter
    {
        public override void Sort(int[] array)
        {
            Array.Sort(array);
        }
    }
}