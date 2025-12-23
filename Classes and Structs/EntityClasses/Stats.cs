using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace DnD_Project.Classes.EntityClasses
{
    public class Stats
    {
        public int TotalScore { get; set; }
        public int Modifier { get; set; }
        public int BaseScore { get; set; }
        public int HumanBonus { get; set; }
        public int AbilityImprovement { get; set; }
        public int MiscBonus { get; set; }
        public int StackingBonus { get; set; }
        public int SetScore { get; set; }
        public int SetTotalScore() =>
            this.TotalScore = this.BaseScore + this.HumanBonus + this.AbilityImprovement + this.MiscBonus + this.StackingBonus + this.SetScore;
        public int SetModifier() =>
            this.Modifier = (int)Math.Floor((0.517241 * this.TotalScore) - 5.51724);
    }
}
