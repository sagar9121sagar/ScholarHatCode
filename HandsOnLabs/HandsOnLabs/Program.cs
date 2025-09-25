using HandsOnLabs.GettingStarted;
using HandsOnLabs.StatementsAndLoops;
using System.Data;

namespace HandsOnLabs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //SumOfAllNumbers sumObj = new SumOfAllNumbers();
            //sumObj.ToSumOfAllNumbers(123);

            //sumObj.ToSumOfAllNumbers(123);

            //area_of_square areaobj = new area_of_square();
            //areaobj.to_calculatearea(10);

            //SwapNumWith3Variable swapObj = new SwapNumWith3Variable();
            //swapObj.SwapNumbers(10, 20);
            //--------------------------------------------------------------------------------------------
            //CharacterIsAlphabetOrNot charobj = new CharacterIsAlphabetOrNot();
            //charobj.ToCharacterIsAlphabetOrNot('S');

            //NumberIsEvenorOdd numobj = new NumberIsEvenorOdd();
            //numobj.ToCheckNumisOddOrEve(10);

            //Leapyear obj = new Leapyear();
            //obj.ToCheckLeapYear();

            //AlphabetIsVowelorConsonant alphabetIsVowelorConsonant = new AlphabetIsVowelorConsonant();
            //alphabetIsVowelorConsonant.toCheckVowelOrConsonant('a');

            //Fibonacci_Series fibonacci_Series = new Fibonacci_Series();
            //fibonacci_Series.TogetFibonasisSeries();

            //Highest_Common_Factor highest_Common_Factor = new Highest_Common_Factor();
            //highest_Common_Factor.togetHCF();
            Least_Common_Factor least_Common_Factor = new Least_Common_Factor();
            least_Common_Factor.togetLCF();
        }
    }
}
