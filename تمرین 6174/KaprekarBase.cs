using System;
using System.Collections.Generic;
using System.Text;


namespace KaprekarRoutine.Core
{
    public abstract class KaprekarBase
    {
        protected int DescendingDigits(int number)
        {
            char[] digits = number.ToString("D4").ToCharArray();
            Array.Sort(digits);
            Array.Reverse(digits);
            return int.Parse(new string(digits));
        }

        protected int AscendingDigits(int number)
        {
            char[] digits = number.ToString("D4").ToCharArray();
            Array.Sort(digits);
            return int.Parse(new string(digits));
        }

        protected bool AllDigitsSame(int number)
        {
            string s = number.ToString("D4");
            return s[0] == s[1] && s[1] == s[2] && s[2] == s[3];
        }
    }
}
