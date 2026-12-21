using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class SafeList<T>
    {
        // Q13: What does the 'default' keyword do in generics?
        // Answer: default(T) gives the default value of T: null for reference
        //         types, 0 for numbers, false for bool, and a zeroed struct
        //         for custom structs. We use it because we can't write null
        //         or 0 when we don't know what T is.
        //
        // Q14: Write a SafeList<T> that returns default when the index is invalid.

        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public T? Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default;
            return _items[index];
        }
    }
}