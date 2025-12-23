using System;
using System.Collections.Generic;
using System.Text;

namespace DnD_Project.Classes.OtherClasses
{
    //AI Overview gave me this but I changed it
    public static class DiceRoller
    {
        private static readonly Random random = new();

        // A method to roll a single die of a specified number of sides
        public static int Roll(int numOfDice, int sides, int bonus)
        {
            // Generates a random number between 1 and 'sides' (inclusive)
            return random.Next(numOfDice, sides) + bonus;
        }
    }

    // Usage in the project:
    // int damage = DiceRoller.Roll(8); // rolls a d8
    // int attackRoll = DiceRoller.Roll(20); // rolls a d20

}
