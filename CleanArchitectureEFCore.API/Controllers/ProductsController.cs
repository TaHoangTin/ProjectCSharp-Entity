using CleanArchitectureEFCore.Application.DTOs; // Sử dụng các DTO.
using CleanArchitectureEFCore.Application.Interfaces; // Sử dụng Interface Service.
using Microsoft.AspNetCore.Mvc; // Sử dụng các class của ASP.NET Core MVC/API.

namespace CleanArchitectureEFCore.API.Controllers // Khai báo namespace cho Controller.
{ // Mở block namespace.
    [Route("api/[controller]")] // Khai báo Route mặc định, URL sẽ có dạng "api/Products" (lấy tên class ProductsController bỏ chữ Controller).
    [ApiController] // Khai báo đây là một API Controller, tự động map data từ Request Body, kiểm tra validation v.v.
    public class ProductsController : ControllerBase // Kế thừa ControllerBase, cung cấp các thuộc tính và phương thức hữu ích cho API.
    { // Mở block class.
        private readonly IProductService _productService; // Biến private để gọi Service.

        public ProductsController(IProductService productService) // Constructor để inject IProductService.
        { // Mở block constructor.
            _productService = productService; // Gán Service.
        } // Đóng block constructor.

        [HttpGet] // Thuộc tính xác định đây là API dạng HTTP GET, dùng để lấy dữ liệu.
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts() // Phương thức xử lý Get tất cả.
        { // Mở block phương thức.
            var products = await _productService.GetAllProductsAsync(); // Gọi Service lấy danh sách.
            return Ok(products); // Trả về HTTP status 200 (OK) kèm theo dữ liệu.
        } // Đóng block phương thức.

        [HttpGet("compare")] // Xác định API dạng HTTP GET với Route "api/Products/compare" để so sánh IEnumerable và IQueryable.
        public async Task<ActionResult<ComparisonResultDto>> CompareEnumerableVsQueryable([FromQuery] decimal minPrice = 100) // Phương thức GET nhận query string minPrice (mặc định là 100).
        { // Mở block phương thức.
            var result = await _productService.CompareEnumerableAndQueryableAsync(minPrice); // Gọi service để thực hiện so sánh.
            return Ok(result); // Trả về HTTP status 200 (OK) cùng báo cáo phân tích chi tiết.
        } // Đóng block phương thức.

        [HttpGet("{id}")] // Xác định API dạng HTTP GET, truyền thêm tham số id trên URL (vd: api/Products/1).
        public async Task<ActionResult<ProductDto>> GetProduct(int id) // Phương thức lấy theo Id.
        { // Mở block phương thức.
            var product = await _productService.GetProductByIdAsync(id); // Gọi Service tìm Product.
            if (product == null) // Nếu không có.
            { // Mở block if.
                return NotFound(); // Trả về HTTP status 404 (Not Found).
            } // Đóng block if.
            return Ok(product); // Trả về 200 OK kèm dữ liệu tìm được.
        } // Đóng block phương thức.

        [HttpPost] // Xác định API dạng HTTP POST, dùng để tạo mới dữ liệu. Dữ liệu sẽ nằm trong Body của Request.
        public async Task<ActionResult> CreateProduct([FromBody] ProductDto productDto) // Phương thức tạo Product.
        { // Mở block phương thức.
            await _productService.AddProductAsync(productDto); // Gọi Service để thêm sản phẩm.
            // Trả về 201 Created. Tham số đầu là Tên của Action Get (để trỏ lại API xem detail), tham số hai là giá trị cho Route, tham số ba là dữ liệu trả về.
            return CreatedAtAction(nameof(GetProduct), new { id = productDto.Id }, productDto); 
        } // Đóng block phương thức.

        [HttpPut("{id}")] // Xác định API dạng HTTP PUT, dùng để cập nhật dữ liệu.
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto productDto) // Phương thức cập nhật.
        { // Mở block phương thức.
            if (id != productDto.Id) // Kiểm tra Id truyền trên URL có khớp với Id trong Body không.
            { // Mở block if.
                return BadRequest(); // Trả về 400 Bad Request nếu không khớp.
            } // Đóng block if.

            await _productService.UpdateProductAsync(productDto); // Gọi Service để cập nhật.
            return NoContent(); // Trả về 204 No Content, báo hiệu đã cập nhật thành công nhưng không trả về dữ liệu gì thêm.
        } // Đóng block phương thức.

        [HttpDelete("{id}")] // Xác định API dạng HTTP DELETE, dùng để xóa dữ liệu.
        public async Task<IActionResult> DeleteProduct(int id) // Phương thức xóa.
        { // Mở block phương thức.
            await _productService.DeleteProductAsync(id); // Gọi Service để xóa.
            return NoContent(); // Trả về 204 No Content báo thành công.
        } // Đóng block phương thức.
    } // Đóng block class.
} // Đóng block namespace.
