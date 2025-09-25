using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.GettingStarted
{
    class SumOfAllNumbers
    {
        public void ToSumOfAllNumbers(int num) 
        {
            int sum = 0;
            int degit;
            while (num > 0)
            {
                degit = num % 10;
                sum = sum + degit;
                num = num / 10;
            }
            Console.WriteLine($"The sum of all numbers is {sum}");
        }
    }
}
