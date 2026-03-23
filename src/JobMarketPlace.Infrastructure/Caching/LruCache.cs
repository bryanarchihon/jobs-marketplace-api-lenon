using JobMarketPlace.Application.Interfaces;

namespace JobMarketPlace.Infrastructure.Caching
{
    public class LruCache<TKey, TValue> : ICache<TKey, TValue> where TKey : notnull
    {
        private readonly int _capacity;
        private readonly Dictionary<TKey, LinkedListNode<CacheEntry>> _map;
        private readonly LinkedList<CacheEntry> _list;
        private readonly object _lock = new();

        public LruCache(int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _capacity = capacity;
            _map = new Dictionary<TKey, LinkedListNode<CacheEntry>>(capacity);
            _list = new LinkedList<CacheEntry>();
        }

        public int Count
        {
            get { lock (_lock) return _map.Count; }
        }

        public bool TryGet(TKey key, out TValue? value)
        {
            lock (_lock)
            {
                if (_map.TryGetValue(key, out var node))
                {
                    // Move to front (most recently used)
                    _list.Remove(node);
                    _list.AddFirst(node);
                    value = node.Value.Value;
                    return true;
                }

                value = default;
                return false;
            }
        }

        public void Set(TKey key, TValue value)
        {
            lock (_lock)
            {
                if (_map.TryGetValue(key, out var existingNode))
                {
                    // Update existing entry and move to front
                    _list.Remove(existingNode);
                    existingNode.Value = new CacheEntry(key, value);
                    _list.AddFirst(existingNode);
                    return;
                }

                // Evict LRU item if at capacity
                if (_map.Count >= _capacity)
                {
                    var lru = _list.Last!;
                    _list.RemoveLast();
                    _map.Remove(lru.Value.Key);
                }

                var newNode = new LinkedListNode<CacheEntry>(new CacheEntry(key, value));
                _list.AddFirst(newNode);
                _map[key] = newNode;
            }
        }

        public void Remove(TKey key)
        {
            lock (_lock)
            {
                if (_map.TryGetValue(key, out var node))
                {
                    _list.Remove(node);
                    _map.Remove(key);
                }
            }
        }

        private record struct CacheEntry(TKey Key, TValue Value);
    }
}
