using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class IntContainer : Container<int>
    {
        // Q19: How can you inherit from a generic class?
        // Way 1) Close the type:  class IntContainer : Container<int>

        public int Sum()
        {
            int sum = 0;
            for (int i = 0; i < Count; i++)
                sum += Get(i);
            return sum;
        }
    }
}