using CleanArchitectureEFCore.Application.Interfaces;
using System;
using System.Collections.Concurrent;

namespace CleanArchitectureEFCore.Infrastructure.Services
{
    // Implementation của ICacheService.
    // Vì được đăng ký ở dạng Singleton, class này sẽ chỉ được khởi tạo ĐÚNG MỘT LẦN DUY NHẤT 
    // trong suốt vòng đời của ứng dụng Web API. Tất cả các request tới sẽ dùng chung 1 object CacheService này.
    public class CacheService : ICacheService
    {
        private readonly Guid _instanceId;
        // Dùng ConcurrentDictionary để đảm bảo thread-safe, do Singleton dùng chung trên nhiều luồng xử lý các request khác nhau.
        private readonly ConcurrentDictionary<string, object> _cacheStore;

        public CacheService()
        {
            _instanceId = Guid.NewGuid();
            _cacheStore = new ConcurrentDictionary<string, object>();
            Console.WriteLine($"[Singleton] CacheService created. TẠO MỘT LẦN DUY NHẤT! Instance ID: {_instanceId}");
        }

        public void Set(string key, object value)
        {
            _cacheStore[key] = value;
            Console.WriteLine($"[Singleton - {_instanceId}] Lưu '{key}' vào Cache.");
        }

        public object Get(string key)
        {
            _cacheStore.TryGetValue(key, out var value);
            Console.WriteLine($"[Singleton - {_instanceId}] Lấy '{key}' từ Cache.");
            return value;
        }
    }
}
