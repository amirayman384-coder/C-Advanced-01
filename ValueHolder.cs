using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class ValueHolder<T> where T : struct
    {
        // Q7: What is the 'struct' constraint? Write an example.
        // Answer: where T : struct means T must be a non-nullable value type
        //         (int, double, bool, DateTime, ...). Classes are not allowed.

        public T? Value { get; set; }
        public bool HasValue => Value.HasValue;
    }
}