using CleanArchitectureEFCore.Application.Interfaces;
using System;

namespace CleanArchitectureEFCore.Infrastructure.Services
{
    // Implementation của IEmailSender.
    // Vì được đăng ký ở dạng Transient, mỗi lần có một Service/Controller nào đó cần IEmailSender, 
    // Container DI sẽ tạo ra một đối tượng EmailSender MỚI HOÀN TOÀN.
    public class EmailSender : IEmailSender
    {
        private readonly Guid _instanceId;

        public EmailSender()
        {
            // Tạo một Guid mới mỗi lần khởi tạo để chứng minh đây là instance mới.
            _instanceId = Guid.NewGuid();
            Console.WriteLine($"[Transient] EmailSender created. Instance ID: {_instanceId}");
        }

        public void SendEmail(string to, string subject, string body)
        {
            // Trong thực tế, đây là nơi tích hợp các thư viện gửi mail như MailKit, SendGrid...
            Console.WriteLine($"[Transient - {_instanceId}] Đang gửi email tới {to}. Tiêu đề: {subject}");
        }
    }
}
