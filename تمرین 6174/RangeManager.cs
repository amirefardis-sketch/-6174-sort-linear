using System;
using System.Collections.Generic;
using System.Text;
using KaprekarRoutine.Algorithms;


namespace KaprekarRoutine.Manager
{
    public class RangeManager
    {
        private KaprekarTester tester = new KaprekarTester();

        public void ExecuteRange(int start, int end)
        {
            if (start > end)
            {
                int temp = start;
                start = end;
                end = temp;
            }

            for (int i = start; i <= end; i++)
            {
                tester.TestNumber(i);
            }
        }
    }
}