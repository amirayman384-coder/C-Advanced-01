using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Pair<TKey, TValue>
    {
        // Q3: What are multiple type parameters? Write Pair<TKey, TValue>.
        // Answer: A generic type can take more than one type parameter,
        //         separated by commas, so each part can have its own type.

        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public override string ToString() => $"({Key}, {Value})";
    }
}