using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Classes.EntityClasses
{
    internal class Skills
    {
        public string? SkillName { get; set; }
        public bool IsProficient { get; set; }
        public string? Modifier { get; set; }
        public int BonusRoll { get; set; }
    }
}
