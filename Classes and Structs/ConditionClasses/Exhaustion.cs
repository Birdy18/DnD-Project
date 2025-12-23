using DnD_Project.Classes.EntityClasses;
using DnD_Project.Classes.OtherClasses;
using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Classes.ConditionClasses
{
    internal class Exhaustion
    {
        public bool IsExhausted { get; set; } = true;
        public int ExhaustionLevel { get; set; }
        private void ExhaustionLevelEffect(Entity e, int exLevel)
        {
            ExhaustionLevel = exLevel;
            switch (exLevel) {
                case 1:
                    //Entity enters disadvantage state on ability checks
                    e.Abilities.Strength.SetModifier;
                    break;
                case 2:
                    //Entity speed is halved
                    e.Characteristics?.Speed = e.Characteristics.Speed / 2;
                    break;
                case 3:
                    //Entity enters disadvantage on attack rolls AND saving throws
                    break;
                case 4:
                    //Entity's max HP is halved
                    e.MaxHitPoints = e.MaxHitPoints / 2; 
                    break;
                case 5:
                    //Entity's Speed is 0
                    e.Characteristics?.Speed = 0;
                    break;
                case 6:
                    //Entity is dead
                    e.CurrentHitPoints = 0;
                    break;
                default:
                    break;
        }
    }

        private int DiceRoller(int v1, int v2)
        {
            throw new NotImplementedException();
        }
    }
