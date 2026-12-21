using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Manager<T> where T : Entity, IPrintable, new()
    {
        // Q12: How do you apply multiple constraints? Write an example.
        // Answer: Separate them with commas. The order is:
        //         class/struct first, then base class, then interfaces,
        //         and new() last.

        public T CreateAndPrint(int id)
        {
            T item = new T();
            item.Id = id;
            item.Print();
            return item;
        }
    }
}