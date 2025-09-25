using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.StatementsAndLoops
{
    class NumberIsEvenorOdd
    {
        public void ToCheckNumisOddOrEve(int num)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine("The given number is even");
            }
            else
            {
                Console.WriteLine("The given number is odd");
            }
        }
    }
}
