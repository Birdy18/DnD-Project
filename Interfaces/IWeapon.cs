using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Interfaces
{
    internal interface IWeapon
    {
        string Name { get; set; }
        string Type { get; set; }
        int Cost { get; set; }
        int Weight { get; set; }
        int Damage { get; set; }
        string DamageType { get; set; }
        string[] Properties { get; set; }
    }
}
