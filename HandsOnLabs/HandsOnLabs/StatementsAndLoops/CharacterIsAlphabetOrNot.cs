using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLabs.StatementsAndLoops
{
    class CharacterIsAlphabetOrNot
    {
        public void ToCharacterIsAlphabetOrNot(Char Charecter)
        {
            if ((Charecter >= 'a' && Charecter <= 'z') || (Charecter >= 'A' && Charecter <= 'Z'))
            {
                Console.WriteLine("The given character is an alphabet");
            }
            else
            {
                Console.WriteLine("The given character is not an alphabet");
            }
        }
    }
}
