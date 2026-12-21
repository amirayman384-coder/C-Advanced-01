using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Counter<T>
    {
        // Q18: How do static members work in generic types?
        // Answer: Each closed generic type (Counter<int>, Counter<string>, ...)
        //         has its OWN copy of the static members.
        //         They are not shared between different type arguments.

        public static int Count;

        public Counter() => Count++;
    }
}