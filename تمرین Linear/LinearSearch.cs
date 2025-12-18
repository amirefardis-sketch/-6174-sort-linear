using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SimpleSearch
{
    public class LinearSearch : Searcher
    {
        public override int Search(int[] array, int target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                    return i;
            }
            return -1;
        }
    }
}