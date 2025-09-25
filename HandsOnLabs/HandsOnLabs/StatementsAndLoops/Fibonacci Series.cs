using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.StatementsAndLoops
{
    class Fibonacci_Series
    {
        public void TogetFibonasisSeries()
        {
            Console.WriteLine("Enter a num to generate fyb series");
            int number = Convert.ToInt32(Console.ReadLine());
            int num1 = 0, num2 = 1, i;
           
            for (i = 1; i <= number; ++i)
            {
                Console.Write($"{num1},"); //0,1,1,2,3,5,8,13,21,34,55,89,144,233,377
                
               int seriesNum = num1 + num2;
                num1 = num2;
                num2 = seriesNum;
            }
        }
    }
}
