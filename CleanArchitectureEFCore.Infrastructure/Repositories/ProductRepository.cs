using CleanArchitectureEFCore.Domain.Entities; // Sử dụng Entity Product từ Domain.
using CleanArchitectureEFCore.Domain.Interfaces; // Sử dụng interface IProductRepository mà class này sẽ kế thừa.
using CleanArchitectureEFCore.Infrastructure.Data; // Sử dụng DbContext để làm việc với DB.
using Microsoft.EntityFrameworkCore; // Sử dụng các phương thức mở rộng của EF Core như ToListAsync, FirstOrDefaultAsync...

namespace CleanArchitectureEFCore.Infrastructure.Repositories // Khai báo namespace chứa các Repository.
{ // Mở block namespace.
    public class ProductRepository : IProductRepository // Khai báo class ProductRepository thực thi interface IProductRepository. Lớp này sẽ trực tiếp giao tiếp với Database qua EF Core.
    { // Mở block class.
        private readonly AppDbContext _context; // Biến private lưu trữ DbContext, để gọi DB.

        public ProductRepository(AppDbContext context) // Constructor sử dụng Dependency Injection để nhận DbContext.
        { // Mở block constructor.
            _context = context; // Gán context.
        } // Đóng block constructor.

        public async Task<IEnumerable<Product>> GetAllAsync() // Phương thức lấy tất cả Product.
        { // Mở block phương thức.
            return await _context.Products.ToListAsync(); // Truy vấn bảng Products và chuyển kết quả thành List bất đồng bộ.
        } // Đóng block phương thức.

        public IQueryable<Product> GetProductsAsQueryable() // Triển khai phương thức lấy IQueryable.
        { // Mở block phương thức.
            return _context.Products.AsQueryable(); // Trả về DbSet Products dưới dạng IQueryable để các tầng trên có thể apply LINQ query trước khi thực thi.
        } // Đóng block phương thức.

        public async Task<Product?> GetByIdAsync(int id) // Phương thức lấy Product theo Id.
        { // Mở block phương thức.
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id); // Tìm kiếm Product có Id khớp với tham số truyền vào. Trả về đối tượng đầu tiên tìm thấy hoặc null.
        } // Đóng block phương thức.

        public async Task AddAsync(Product product) // Phương thức thêm Product.
        { // Mở block phương thức.
            await _context.Products.AddAsync(product); // Thêm đối tượng Product mới vào DbContext (lúc này chỉ lưu ở bộ nhớ tạm).
            await _context.SaveChangesAsync(); // Lưu thực sự các thay đổi (gọi lệnh INSERT) xuống Database.
        } // Đóng block phương thức.

        public async Task UpdateAsync(Product product) // Phương thức cập nhật Product.
        { // Mở block phương thức.
            _context.Products.Update(product); // Đánh dấu đối tượng này đã bị thay đổi.
            await _context.SaveChangesAsync(); // Lưu các thay đổi (gọi lệnh UPDATE) xuống DB.
        } // Đóng block phương thức.

        public async Task DeleteAsync(int id) // Phương thức xóa Product theo Id.
        { // Mở block phương thức.
            var product = await GetByIdAsync(id); // Lấy sản phẩm cần xóa lên.
            if (product != null) // Nếu tìm thấy sản phẩm.
            { // Mở block if.
                _context.Products.Remove(product); // Đánh dấu đối tượng này là cần xóa.
                await _context.SaveChangesAsync(); // Thực thi thay đổi (gọi lệnh DELETE) trên DB.
            } // Đóng block if.
        } // Đóng block phương thức.
    } // Đóng block class.
} // Đóng block namespace.
