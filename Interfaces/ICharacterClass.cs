using DnD_Project.Classes.EntityClasses;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Interfaces
{
    internal interface ICharacterClass
    {
        public string Name { get; }
        public int ClassLevel { get; set; }
        public int HitPointDie { get; set; }
        public SavingThrows[] SavingThrowProficiencies { get; set; }
        public Skills[] SkillProficiencies { get; set; }
        public string WeaponProficiencies { get; set; }
        public string ArmorTraining { get; set; }
        public List<string> StartingEquipment {get; set;}
    }
}
