using CleanArchitectureEFCore.Domain.Entities; // Sử dụng Entity Product từ tầng Domain.
using Microsoft.EntityFrameworkCore; // Khai báo sử dụng thư viện Entity Framework Core để thao tác với cơ sở dữ liệu.

namespace CleanArchitectureEFCore.Infrastructure.Data // Định nghĩa namespace cho phần quản lý Database trong tầng Infrastructure.
{ // Mở block namespace.
    public class AppDbContext : DbContext // Class AppDbContext kế thừa từ lớp DbContext của Entity Framework Core. Đây là "cầu nối" chính giữa ứng dụng và cơ sở dữ liệu.
    { // Mở block class.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) // Constructor nhận cấu hình (ví dụ chuỗi kết nối) và truyền nó (base(options)) cho lớp cha DbContext.
        { // Mở block constructor.
        } // Đóng block constructor.

        public DbSet<Product> Products { get; set; } // Khai báo một thuộc tính DbSet kiểu Product. Entity Framework sẽ tự động tạo một bảng trong database (có tên là Products) dựa trên Entity này.

        protected override void OnModelCreating(ModelBuilder modelBuilder) // Ghi đè phương thức OnModelCreating để cấu hình thêm chi tiết cho các Entity (Fluent API).
        { // Mở block phương thức.
            base.OnModelCreating(modelBuilder); // Gọi phương thức của lớp cha.

            modelBuilder.Entity<Product>(entity => // Bắt đầu cấu hình cho Entity Product.
            { // Mở block cấu hình Entity.
                entity.HasKey(e => e.Id); // Cấu hình thuộc tính Id làm Khóa chính (Primary Key). Mặc định EF cũng tự nhận diện Id là khóa chính, nhưng viết ra cho rõ ràng.
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100); // Ràng buộc trường Name không được phép null (IsRequired) và độ dài tối đa là 100 ký tự.
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)"); // Chỉ định kiểu dữ liệu trong SQL Server là decimal với 18 chữ số tổng cộng và 2 chữ số thập phân.
            }); // Đóng cấu hình Entity.
        } // Đóng block phương thức.
    } // Đóng block class.
} // Đóng block namespace.
