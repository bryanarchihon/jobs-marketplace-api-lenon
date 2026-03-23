namespace JobMarketPlace.Application.Interfaces
{
    public interface ICache<TKey, TValue> where TKey : notnull
    {
        bool TryGet(TKey key, out TValue? value);
        void Set(TKey key, TValue value);
        void Remove(TKey key);
    }
}
