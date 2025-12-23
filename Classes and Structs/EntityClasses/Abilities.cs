using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace DnD_Project.Classes.EntityClasses
{
    internal class Abilities
    {
        public Stats? Strength { get; set; }
        public Stats? Dexterity { get; set; }
        public Stats? Constitution { get; set; }
        public Stats? Intelligence { get; set; }
        public Stats? Wisdom { get; set; }
        public Stats? Charisma { get; set; }
    }
}
