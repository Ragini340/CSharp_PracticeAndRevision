using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Flyweight_Pattern
{
    class Demo
    {
        public void Execute()
        {
            CharacterFactory factory = new CharacterFactory();

            Character character = factory.GetCharacter("Arial");

            character.Display("A");
        }
    }
}