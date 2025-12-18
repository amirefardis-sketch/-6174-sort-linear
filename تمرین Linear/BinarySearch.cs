using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SimpleSearch
{
    public class BinarySearch : Searcher
    {
        public override int Search(int[] array, int target)
        {
            Array.Sort(array); 

            int left = 0, right = array.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (array[mid] == target)
                    return mid;
                else if (array[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }
    }
}