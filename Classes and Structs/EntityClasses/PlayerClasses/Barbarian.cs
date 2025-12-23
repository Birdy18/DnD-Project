using DnD_Project.Classes.EntityClasses;
using DnD_Project.Classes.OtherClasses;
using DnD_Project.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace DnD_Project.Classes_and_Structs.EntityClasses.PlayerClasses
{
    internal class Barbarian: ICharacterClass
    {
        public Barbarian() { }

        public string Name => "Barbarian";
        public int ClassLevel => 1;
        public int HitPointDie => DiceRoller.Roll(1, 8, 0);
        public SavingThrows[] SavingThrowProficiencies => [ST_Strength, ST_Constitution];
        public Skills[] SkillProficiencies { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string WeaponProficiencies { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string ArmorTraining { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<string> StartingEquipment { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
