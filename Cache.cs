using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Cache<TKey, TValue> where TKey : notnull
    {
        // Q20: Complete Exercise - Create a generic Cache<TKey, TValue>
        //      with Add, Get, Remove, Contains, and expiration support.

        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime ExpiresAt { get; set; }

            public CacheItem(TValue value, DateTime expiresAt)
            {
                Value = value;
                ExpiresAt = expiresAt;
            }

            public bool IsExpired => DateTime.Now >= ExpiresAt;
        }

        private readonly Dictionary<TKey, CacheItem> _items = new Dictionary<TKey, CacheItem>();
        private readonly TimeSpan _defaultExpiration;

        public Cache(TimeSpan defaultExpiration)
        {
            _defaultExpiration = defaultExpiration;
        }

        public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        {
            DateTime expiresAt = DateTime.Now + (expiration ?? _defaultExpiration);
            _items[key] = new CacheItem(value, expiresAt);
        }

        public TValue? Get(TKey key)
        {
            if (_items.TryGetValue(key, out CacheItem? item))
            {
                if (!item.IsExpired)
                    return item.Value;

                _items.Remove(key);
            }
            return default;
        }

        public bool Remove(TKey key) => _items.Remove(key);

        public bool Contains(TKey key)
        {
            if (_items.TryGetValue(key, out CacheItem? item))
            {
                if (!item.IsExpired)
                    return true;

                _items.Remove(key);
            }
            return false;
        }

        public int RemoveExpired()
        {
            List<TKey> expiredKeys = _items
                .Where(p => p.Value.IsExpired)
                .Select(p => p.Key)
                .ToList();

            foreach (TKey key in expiredKeys)
                _items.Remove(key);

            return expiredKeys.Count;
        }

        public int Count => _items.Count(p => !p.Value.IsExpired);
    }
}