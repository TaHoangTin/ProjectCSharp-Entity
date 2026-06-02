namespace CleanArchitectureEFCore.Application.Interfaces
{
    // Interface mô tả dịch vụ Caching để lưu trữ dữ liệu tạm thời.
    // Dịch vụ này nên đăng ký dưới dạng Singleton vì:
    // - Cần lưu trữ và chia sẻ một vùng nhớ (state) chung cho toàn bộ ứng dụng (cho tất cả các HTTP request).
    // - Việc khởi tạo nhiều instance sẽ gây lãng phí bộ nhớ và mất đi ý nghĩa của một bộ nhớ Cache tập trung.
    public interface ICacheService
    {
        void Set(string key, object value);
        object Get(string key);
    }
}
