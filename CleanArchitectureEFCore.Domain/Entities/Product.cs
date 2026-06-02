namespace CleanArchitectureEFCore.Domain.Entities // Định nghĩa namespace (không gian tên) cho lớp này, giúp tổ chức code và tránh xung đột tên.
{ // Mở block của namespace.
    public class Product // Khai báo một public class có tên là Product, đại diện cho thực thể Sản phẩm trong database.
    { // Mở block của class.
        public int Id { get; set; } // Khai báo thuộc tính Id kiểu số nguyên (int), đóng vai trò là Khóa chính (Primary Key) trong database.
        
        public string Name { get; set; } = string.Empty; // Khai báo thuộc tính Name kiểu chuỗi (string), dùng để lưu tên sản phẩm. Khởi tạo giá trị rỗng để tránh lỗi null.
        
        public decimal Price { get; set; } // Khai báo thuộc tính Price kiểu thập phân (decimal), dùng để lưu giá của sản phẩm.
        
        public string Description { get; set; } = string.Empty; // Khai báo thuộc tính Description kiểu chuỗi (string), dùng để lưu mô tả chi tiết của sản phẩm. Khởi tạo giá trị rỗng.
    } // Đóng block của class.
} // Đóng block của namespace.
