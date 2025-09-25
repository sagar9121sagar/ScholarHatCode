using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.StatementsAndLoops
{
    class Highest_Common_Factor
    {
        public void togetHCF() 
        {
            int num1, num2, i, maxnum=0;
            Console.WriteLine("Enter the first number");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the second number");
            num2 = Convert.ToInt32(Console.ReadLine());
            for (i = 1; i <= num1 && i <= num2; i++)
            {
                if (num1 % i == 0 && num2 % i == 0)
                {
                    maxnum = i;
                }
            }
            Console.WriteLine($"HCF for {num1} & {num2} is : {maxnum}");
        }
    }
}
