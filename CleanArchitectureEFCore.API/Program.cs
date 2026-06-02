using CleanArchitectureEFCore.Application.Interfaces; // Sử dụng IProductService, IEmailSender, ICacheService từ Application layer.
using CleanArchitectureEFCore.Application.Services; // Sử dụng ProductService từ Application layer.
using CleanArchitectureEFCore.Domain.Interfaces; // Sử dụng IProductRepository từ Domain layer.
using CleanArchitectureEFCore.Infrastructure.Data; // Sử dụng AppDbContext từ Infrastructure layer.
using CleanArchitectureEFCore.Infrastructure.Repositories; // Sử dụng ProductRepository từ Infrastructure layer.
using CleanArchitectureEFCore.Infrastructure.Services; // Sử dụng EmailSender, CacheService từ Infrastructure layer.
using Microsoft.EntityFrameworkCore; // Sử dụng Entity Framework Core.

var builder = WebApplication.CreateBuilder(args); // Khởi tạo WebApplication builder. Đối tượng này dùng để cấu hình ứng dụng.

// Add services to the container. // Bắt đầu đăng ký các Service vào Dependency Injection Container.

builder.Services.AddControllers(); // Đăng ký các Controllers cho ứng dụng API.

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle // Comment mặc định của template.
builder.Services.AddEndpointsApiExplorer(); // Hỗ trợ tạo Document API.
builder.Services.AddSwaggerGen(); // Đăng ký Swagger (công cụ sinh UI test API).

// Đăng ký Entity Framework Core DbContext
builder.Services.AddDbContext<AppDbContext>(options => // Đăng ký AppDbContext vào DI container với Scoped lifetime (mỗi Request HTTP tạo 1 object).
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Chỉ định sử dụng SQL Server và lấy chuỗi kết nối từ file appsettings.json.

// Đăng ký các Layer Services vào Dependency Injection

// 1. SCOPED: Tạo MỘT instance duy nhất cho MỖI HTTP REQUEST. Các component gọi trong cùng 1 request sẽ dùng chung instance này.
// Dùng phổ biến nhất cho Repository, UnitOfWork, Application Services.
builder.Services.AddScoped<IProductRepository, ProductRepository>(); 
builder.Services.AddScoped<IProductService, ProductService>(); 

// 2. TRANSIENT: Tạo MỚI một instance MỖI KHI có class yêu cầu.
// Dùng cho các service nhẹ nhàng, xử lý độc lập, không lưu trữ trạng thái (stateless) ví dụ như Utility, Helper, Gửi Email.
builder.Services.AddTransient<IEmailSender, EmailSender>(); 

// 3. SINGLETON: Tạo MỘT instance DUY NHẤT xuyên suốt vòng đời của ứng dụng (từ lúc chạy app đến lúc tắt app).
// Dùng cho các dịch vụ lưu trữ trạng thái dùng chung (Cache), cấu hình (Configuration), hoặc các Background Service chạy ngầm.
builder.Services.AddSingleton<ICacheService, CacheService>(); 

var app = builder.Build(); // Sau khi đã cấu hình xong, gọi Build() để sinh ra đối tượng WebApplication.

// Configure the HTTP request pipeline. // Cấu hình Pipeline, các Middleware mà Request sẽ đi qua.
if (app.Environment.IsDevelopment()) // Kiểm tra nếu ứng dụng đang chạy ở môi trường Development (Lập trình).
{ // Mở block if.
    app.UseSwagger(); // Bật middleware Swagger (chỉ trên Dev để test API).
    app.UseSwaggerUI(); // Bật middleware tạo giao diện UI Swagger (trang /swagger).
} // Đóng block if.

app.UseHttpsRedirection(); // Tự động chuyển hướng các Request HTTP sang HTTPS để bảo mật.

app.UseAuthorization(); // Bật middleware kiểm tra phân quyền (Dù ở app này chưa dùng nhưng mặc định template có).

app.MapControllers(); // Cấu hình ánh xạ (routing) các Request đến đúng Controller của nó.

app.Run(); // Khởi chạy ứng dụng Web API lắng nghe các Request tới.
