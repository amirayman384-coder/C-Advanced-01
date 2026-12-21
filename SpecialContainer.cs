using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class SpecialContainer<T> : Container<T>
    {
        // Q19, Way 2) Keep it generic:  class SpecialContainer<T> : Container<T>

        public T Last() => Get(Count - 1);
    }
}