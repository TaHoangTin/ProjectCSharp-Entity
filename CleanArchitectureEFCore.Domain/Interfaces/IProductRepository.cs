using System.Linq; // Sử dụng Linq để định nghĩa IQueryable
using CleanArchitectureEFCore.Domain.Entities; // Sử dụng thư viện/namespace chứa class Product để có thể sử dụng kiểu dữ liệu này.

namespace CleanArchitectureEFCore.Domain.Interfaces // Định nghĩa namespace cho interface này, nằm trong layer Domain.
{ // Mở block của namespace.
    public interface IProductRepository // Khai báo một public interface có tên IProductRepository. Interface này định nghĩa các phương thức (hợp đồng) mà Repository phải thực thi.
    { // Mở block của interface.
        Task<IEnumerable<Product>> GetAllAsync(); // Khai báo phương thức bất đồng bộ (async) trả về một danh sách (IEnumerable) các đối tượng Product. Dùng để lấy tất cả sản phẩm.
        
        IQueryable<Product> GetProductsAsQueryable(); // Khai báo phương thức trả về IQueryable để truy vấn trì hoãn (Deferred Execution) trên Database.
        
        Task<Product?> GetByIdAsync(int id); // Khai báo phương thức bất đồng bộ trả về một đối tượng Product (có thể null nếu không tìm thấy) dựa trên Id truyền vào. Dùng để lấy 1 sản phẩm theo Id.
        
        Task AddAsync(Product product); // Khai báo phương thức bất đồng bộ không trả về giá trị (Task), nhận vào 1 đối tượng Product. Dùng để thêm một sản phẩm mới vào database.
        
        Task UpdateAsync(Product product); // Khai báo phương thức bất đồng bộ không trả về giá trị (Task), nhận vào 1 đối tượng Product đã được thay đổi. Dùng để cập nhật thông tin sản phẩm.
        
        Task DeleteAsync(int id); // Khai báo phương thức bất đồng bộ không trả về giá trị (Task), nhận vào 1 Id. Dùng để xóa sản phẩm có Id tương ứng khỏi database.
    } // Đóng block của interface.
} // Đóng block của namespace.
