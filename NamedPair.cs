using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class NamedPair<TValue> : Pair<string, TValue>
    {
        // Q19, Way 3) Mix:  class NamedPair<TValue> : Pair<string, TValue>

        public NamedPair(string name, TValue value) : base(name, value) { }
    }
}