using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.StatementsAndLoops
{
    class Number_Is_Positive_or_Negative
    {
        public void Number_Is_Positive_or()
        {
            Console.WriteLine("Enter the number");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num > 0)
            {
                Console.WriteLine("The given number is positive");
            }
            else if (num < 0)
            {
                Console.WriteLine("The given number is negative");
            }
            else
            {
                Console.WriteLine("The given number is zero");
            }   
        }
    }
}
