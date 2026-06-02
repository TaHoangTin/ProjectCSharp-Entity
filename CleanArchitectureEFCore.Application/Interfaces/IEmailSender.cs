namespace CleanArchitectureEFCore.Application.Interfaces
{
    // Interface mô tả dịch vụ gửi email.
    // Dịch vụ này nên đăng ký dưới dạng Transient vì:
    // - Nó là stateless (không lưu trữ trạng thái dữ liệu).
    // - Mỗi lần gọi xử lý đều độc lập, nhanh gọn, tạo xong dùng và hủy đi, không cần share thông tin giữa các request hay các class khác.
    public interface IEmailSender
    {
        void SendEmail(string to, string subject, string body);
    }
}
