using System;
using System.Collections.Generic;
namespace SingletonExample
{
    class Program
    {
        static void Main(string[] args)
        {
            CacheManager cache = CacheManager.Instance;
            Console.WriteLine("Добавляем данные в кэш...");
            cache.AddToCache("AppVersion", "1.0.2");
            cache.AddToCache("IsLoggedIn", true);
            string version = (string)cache.GetFromCache("AppVersion");
            bool status = (bool)cache.GetFromCache("IsLoggedIn");
            Console.WriteLine($"Версия приложения: {version}");
            Console.WriteLine($"Пользователь залогинен: {status}");
            CacheManager anotherRef = CacheManager.Instance;
            if (ReferenceEquals(cache, anotherRef))
            {
                Console.WriteLine("\n[Успех] Оба объекта ссылаются на один и тот же экземпляр.");
            }
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
    public class CacheManager
    {
        private readonly Dictionary<string, object> _cache = new Dictionary<string, object>();
        private static readonly Lazy<CacheManager> _instance =
            new Lazy<CacheManager>(() => new CacheManager());
        private CacheManager()
        {
        }
        public static CacheManager Instance
        {
            get { return _instance.Value; }
        }
        public void AddToCache(string key, object value)
        {
            _cache[key] = value;
        }
        public object GetFromCache(string key)
        {
            if (_cache.TryGetValue(key, out var value))
            {
                return value;
            }
            return null;
        }
    }
}
