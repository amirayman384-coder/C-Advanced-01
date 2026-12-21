using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class DogProducer : IProducer<Dog>
    {
        // Q15 (implementation)

        public Dog Produce() => new Dog();
    }
}