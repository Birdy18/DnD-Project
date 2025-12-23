using DnD_Project.Classes.OtherClasses;
using DnD_Project.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Classes_and_Structs.WeaponClasses
{
    internal class Greataxe : IWeapon
    {
        public Greataxe() { }
        public Greataxe(string name, string type, int cost, int weight, int damage, string damageType, string[] properties) =>
            (Name, Type, Cost, Weight, Damage, DamageType, Properties) = (name, type, cost, weight, damage, damageType, properties);

        public string Name { get; set; } = "Greataxe";
        public string Type { get; set; } = "Martial Melee Weapon";
        public int Cost { get; set; } = 30;
        public int Weight { get; set; } = 7;
        public int Damage { get; set; } = DiceRoller.Roll(1, 12, 0);
        public string DamageType { get; set; } = "Slashing";
        public string[] Properties { get; set; } = ["Heavy", "Two-Handed", "Cleave"];
    }
}
