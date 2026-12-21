using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Printer<T> where T : IPrintable
    {
        // Q10: What is the interface constraint? Write an example.
        // Answer: where T : IPrintable means T must implement that interface,
        //         so we can call its members on T.

        public void PrintItem(T item) => item.Print();
    }
}