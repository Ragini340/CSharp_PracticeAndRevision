using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Flyweight_Pattern
{
    class CharacterFactory
    {
        private readonly Dictionary<string, Character> cache = new();

        public Character GetCharacter(string font)
        {
            if (!cache.ContainsKey(font))
            {
                cache[font] = new Character(font);
            }

            return cache[font];
        }
    }
}