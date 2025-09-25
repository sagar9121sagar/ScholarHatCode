using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace HandsOnLabs.StatementsAndLoops
{
    class Leapyear
    {
        public void ToCheckLeapYear()
        {
            Console.WriteLine("Enter the year");
            int year=Convert.ToInt32(Console.ReadLine());
            if ((year % 4 == 0)|| (year % 100 == 0) && (year %400==0))
            {
                Console.WriteLine("The given year is  a leap year");
            }
            else
            {
                Console.WriteLine("The given year is not a leap year");
            }
        }
    }
}
