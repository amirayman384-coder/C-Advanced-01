using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class AnimalConsumer : IConsumer<Animal>
    {
        // Q16 (implementation)

        public void Consume(Animal item) => Console.WriteLine($"Consuming {item.Name}");
    }
}