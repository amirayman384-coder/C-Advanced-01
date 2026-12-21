using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Container<T>
    {
        // Q2: Write a generic class Container<T> with Add and Get methods.

        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _items[index];
        }

        public int Count => _items.Count;
    }
}