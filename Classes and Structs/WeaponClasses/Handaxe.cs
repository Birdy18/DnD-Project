using DnD_Project.Classes.OtherClasses;
using DnD_Project.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace DnD_Project.Classes_and_Structs.WeaponClasses
{
    internal class Handaxe : IWeapon
    {
        public Handaxe() { }

        public Handaxe(string name, string type, int cost, int weight, int damage, string damageType, string[] properties) =>
            (Name, Type, Cost, Weight, Damage, DamageType, Properties) = (name, type, cost, weight, damage, damageType, properties);

        public string Name { get; set; } = "Handaxe";
        public string Type { get; set; } = "Simple Melee Weapon";
        public int Cost { get; set; } = 5;
        public int Weight { get; set; } = 2;
        public int Damage { get; set; } = DiceRoller.Roll(1, 6, 0);
        public string DamageType { get; set; } = "Slashing";
        public string[] Properties { get; set; } = ["Light", "Thrown (range 20/60)", "Vex"];
    }
}
