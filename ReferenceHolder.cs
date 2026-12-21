using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class ReferenceHolder<T> where T : class
    {
        // Q8: What is the 'class' constraint? Write an example.
        // Answer: where T : class means T must be a reference type
        //         (class, interface, delegate, array). int is not allowed.

        public T? Item { get; set; }
        public bool IsNull => Item == null;
    }
}