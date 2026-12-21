using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal interface IProducer<out T>
    {
        // Q15: What is covariance? Explain the 'out' keyword.
        // Answer: Covariance lets you use a MORE DERIVED type than specified.
        //         IProducer<Dog> can be assigned to IProducer<Animal>.
        //         'out' marks the type parameter as output only
        //         (it can be returned, not used as a method parameter).
        //         Example in .NET: IEnumerable<out T>.

        T Produce();
    }
}