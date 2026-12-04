using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w9_graphs
{
    internal class largestNumbers
    {
        public static long LargestNumber(int[] inputs)
        {
            Array.Sort(inputs);
            Array.Reverse(inputs);

            var figures = string.Join("", inputs);
            long figurine = long.Parse(figures);

            return figurine;
        }
    }
}
