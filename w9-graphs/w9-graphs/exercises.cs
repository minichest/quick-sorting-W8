using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w9_graphs
{
    public class exercises
    {
        public static int MinExercises(int target, int[] credits)
        {
            // work out largest number less than target number
            var num_coins = 0;

            while (target > 0) {
                for (int i = 0; i < credits.Length; i++)
                {
                    if (credits[i] <= target)
                    {
                        target -= credits[i];
                        num_coins++;
                    }
                }
            }

            return num_coins;
        }

    }
}
