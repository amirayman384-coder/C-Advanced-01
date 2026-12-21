using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal static class GenericMethods
    {
        // Q4: What is a generic method? Write Swap<T> method.
        // Answer: A generic method has its own type parameter after the
        //         method name. The compiler usually infers T from the arguments.
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        // Q5: Write a generic method FindMax<T> that finds maximum value.
        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length == 0)
                throw new ArgumentException("Array cannot be empty.");

            T max = items[0];
            foreach (T item in items)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;
        }
    }
}