using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class InMemoryRepository<T> : IRepository<T> where T : Entity
    {
        // Q6 (implementation of IRepository<T>)

        private readonly List<T> _data = new List<T>();

        public void Add(T item) => _data.Add(item);

        public T? GetById(int id) => _data.FirstOrDefault(x => x.Id == id);

        public IEnumerable<T> GetAll() => _data;

        public bool Remove(int id)
        {
            T? item = GetById(id);
            return item != null && _data.Remove(item);
        }
    }
}