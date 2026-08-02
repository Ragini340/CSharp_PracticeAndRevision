using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Design_Patterns.Flyweight_Pattern
{
    class Character
    {
        public string Font { get; }

        public Character(string font)
        {
            Font = font;
        }

        public void Display(string value)
        {
            Console.WriteLine($"{value} using {Font}");
        }
    }
}