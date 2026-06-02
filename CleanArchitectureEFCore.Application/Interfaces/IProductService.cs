using CleanArchitectureEFCore.Application.DTOs; // Nhập namespace chứa ProductDto để sử dụng trong interface này.

namespace CleanArchitectureEFCore.Application.Interfaces // Khai báo namespace cho interface Service thuộc tầng Application.
{ // Mở block namespace.
    public interface IProductService // Khai báo public interface IProductService, định nghĩa các chức năng (nghiệp vụ) mà tầng Application cung cấp cho tầng Presentation (API) gọi.
    { // Mở block interface.
        Task<IEnumerable<ProductDto>> GetAllProductsAsync(); // Phương thức bất đồng bộ trả về danh sách các ProductDto. API sẽ gọi phương thức này để lấy dữ liệu hiển thị.
        
        Task<ComparisonResultDto> CompareEnumerableAndQueryableAsync(decimal minPrice); // Phương thức so sánh hiệu năng và cơ chế thực thi giữa IEnumerable và IQueryable.
        
        Task<ProductDto?> GetProductByIdAsync(int id); // Phương thức bất đồng bộ trả về 1 ProductDto theo Id. Dùng để lấy chi tiết 1 sản phẩm.
        
        Task AddProductAsync(ProductDto productDto); // Phương thức bất đồng bộ để thêm 1 sản phẩm mới. Nhận tham số đầu vào là 1 ProductDto từ người dùng gửi lên.
        
        Task UpdateProductAsync(ProductDto productDto); // Phương thức bất đồng bộ để cập nhật sản phẩm. Nhận vào ProductDto chứa thông tin mới.
        
        Task DeleteProductAsync(int id); // Phương thức bất đồng bộ để xóa sản phẩm dựa trên Id.
    } // Đóng block interface.
} // Đóng block namespace.
