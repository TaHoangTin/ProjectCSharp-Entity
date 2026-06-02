namespace CleanArchitectureEFCore.Application.DTOs // Khai báo namespace cho lớp DTO (Data Transfer Object) thuộc tầng Application.
{ // Mở block của namespace.
    public class ProductDto // Khai báo một public class tên là ProductDto. Lớp này dùng để chuyển dữ liệu giữa các tầng mà không lộ cấu trúc thực thể (Entity) gốc ra ngoài API.
    { // Mở block của class.
        public int Id { get; set; } // Thuộc tính Id để chứa mã của sản phẩm khi truyền qua lại.
        
        public string Name { get; set; } = string.Empty; // Thuộc tính Name để chứa tên của sản phẩm, gán mặc định là chuỗi rỗng.
        
        public decimal Price { get; set; } // Thuộc tính Price để chứa giá của sản phẩm.
        
        public string Description { get; set; } = string.Empty; // Thuộc tính Description để chứa mô tả của sản phẩm, gán mặc định là chuỗi rỗng.
    } // Đóng block của class.
} // Đóng block của namespace.
