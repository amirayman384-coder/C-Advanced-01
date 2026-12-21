using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class EntityPrinter<T> where T : Entity
    {
        // Q11: What is the base class constraint? Write an example.
        // Answer: where T : Entity means T must be Entity or inherit from it,
        //         so we can use the base class members (like Id) on T.

        public void ShowId(T entity) => Console.WriteLine($"Entity Id = {entity.Id}");
    }
}