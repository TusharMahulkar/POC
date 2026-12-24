namespace Learning
{
    public interface ICacheService
    {
        void Insert<T>( string key, T value, TimeSpan? expiration = null);

        T? Get<T>(string key);

        bool Update<T>( string key, Func<T, T> updateFunc, TimeSpan? expiration = null);

        void Remove(string key);

        bool Exists(string key);
    }
}
