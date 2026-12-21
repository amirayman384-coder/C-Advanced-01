using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal interface IConsumer<in T>
    {
        // Q16: What is contravariance? Explain the 'in' keyword.
        // Answer: Contravariance lets you use a LESS DERIVED type than specified.
        //         IConsumer<Animal> can be assigned to IConsumer<Dog>.
        //         'in' marks the type parameter as input only
        //         (it can be a method parameter, not a return type).
        //         Example in .NET: Action<in T>, IComparer<in T>.

        void Consume(T item);
    }
}