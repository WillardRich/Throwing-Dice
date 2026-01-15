using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Throwing_Dice
{
    public class RollDice
    {
        public static int[] Roll(int NumberRolls)
        {
            int[] numbers = new int[11];
            for (int i = 0; i < NumberRolls; i++) {
                int randomNumber = Random.Shared.Next(1, 7);
                int randomNumber2 = Random.Shared.Next(1, 7);
                int added = randomNumber + randomNumber2;
                numbers[added - 2] += 1;
            }
            return numbers;
        }

    }
}
