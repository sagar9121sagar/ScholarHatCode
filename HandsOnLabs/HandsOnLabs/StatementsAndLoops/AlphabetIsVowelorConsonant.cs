using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.StatementsAndLoops
{
    class AlphabetIsVowelorConsonant
    {
        public void toCheckVowelOrConsonant(char ch)
        {
            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u' || ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U')
            {
                Console.WriteLine("The given character is a vowel");
            }
            else
            {
                Console.WriteLine("The given character is a consonant");
            }
        }
    }
}
