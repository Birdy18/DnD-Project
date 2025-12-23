using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Classes.EntityClasses
{
    internal class Characteristics
    {
        public Alignment EntityAlignment { get; set; }
        public string? Gender { get; set; }
        public string? Eyes { get; set; }
        public string? Size { get; set; }
        public int Height { get; set; }
        public string? Faith { get; set; }
        public string? Hair { get; set; }
        public string? Skin { get; set; }
        public int Age { get; set; }
        public int Weight { get; set; }
        public string[]? PersonalityTraits { get; set; }
        public string[]? Ideals { get; set; }
        public string[]? Bonds { get; set; }
        public string[]? Flaws { get; set; }
        public int Speed { get; set; }
    }

    public enum Alignment
    {
        LawfulGood,
        NeutralGood,
        ChaoticGood,
        LawfulNeutral,
        Neutral,
        ChaoticNeutral,
        LawfulEvil,
        NeutralEvil,
        ChaoticEvil
    }
}
