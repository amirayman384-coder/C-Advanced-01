using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Customer : Entity, IPrintable
    {
        // Sample class used to test Q6 to Q12.

        public string Name { get; set; } = "";

        public void Print() => Console.WriteLine($"Customer #{Id}: {Name}");
    }
}