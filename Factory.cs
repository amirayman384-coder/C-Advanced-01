using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Factory<T> where T : new()
    {
        // Q9: What is the 'new()' constraint? Write an example.
        // Answer: where T : new() means T must have a public parameterless
        //         constructor, so we can write new T() inside generic code.
        //         It must come last in the constraints list.

        public T Create() => new T();
    }
}