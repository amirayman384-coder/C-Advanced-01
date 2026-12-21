using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal interface IRepository<T>
    {
        // Q6: What is a generic interface? Write IRepository<T>.
        // Answer: An interface with a type parameter. It defines a contract
        //         that works for any type; each implementation picks the type.

        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        bool Remove(int id);
    }
}