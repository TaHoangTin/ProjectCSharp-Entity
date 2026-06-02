using System.Linq; // Sử dụng Linq để thao tác với bộ sưu tập dữ liệu.
using System.Diagnostics; // Sử dụng Stopwatch để đo thời gian thực thi.
using CleanArchitectureEFCore.Application.DTOs; // Sử dụng các DTO của tầng Application.
using CleanArchitectureEFCore.Application.Interfaces; // Sử dụng các Interface (Service) của tầng Application.
using CleanArchitectureEFCore.Domain.Entities; // Sử dụng các Entity của tầng Domain.
using CleanArchitectureEFCore.Domain.Interfaces; // Sử dụng các Interface (Repository) của tầng Domain.

namespace CleanArchitectureEFCore.Application.Services // Khai báo namespace cho lớp triển khai logic nghiệp vụ (Service) ở tầng Application.
{ // Mở block namespace.
    public class ProductService : IProductService // Khai báo class ProductService kế thừa (triển khai) interface IProductService.
    { // Mở block class.
        private readonly IProductRepository _productRepository; // Khai báo một biến private readonly kiểu IProductRepository để lưu trữ đối tượng repository. Đây là Dependency Injection.

        public ProductService(IProductRepository productRepository) // Constructor của class, nhận một IProductRepository được inject vào.
        { // Mở block constructor.
            _productRepository = productRepository; // Gán đối tượng repository được truyền vào cho biến cục bộ.
        } // Đóng block constructor.

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync() // Triển khai phương thức lấy tất cả sản phẩm. Dùng từ khóa async vì bên trong có gọi hàm await.
        { // Mở block phương thức.
            var products = await _productRepository.GetAllAsync(); // Gọi phương thức của Repository để lấy danh sách Entity (Product) từ database, và chờ (await) kết quả.
            // Dưới đây là việc chuyển đổi (mapping) từ Entity (Product) sang DTO (ProductDto) để trả về cho API. Ở dự án thực tế có thể dùng AutoMapper.
            return products.Select(p => new ProductDto // Duyệt qua từng sản phẩm và tạo ra 1 đối tượng ProductDto mới tương ứng.
            { // Mở khởi tạo ProductDto.
                Id = p.Id, // Gán Id.
                Name = p.Name, // Gán Name.
                Price = p.Price, // Gán Price.
                Description = p.Description // Gán Description.
            }); // Trả về tập hợp các ProductDto.
        } // Đóng block phương thức.

        public async Task<ComparisonResultDto> CompareEnumerableAndQueryableAsync(decimal minPrice) // Triển khai phương thức so sánh IEnumerable và IQueryable.
        { // Mở block phương thức.
            // Tự động seed dữ liệu mẫu nếu database đang trống để demo trực quan nhất.
            var existingProducts = await _productRepository.GetAllAsync();
            if (!existingProducts.Any())
            { // Mở block if seed.
                var seedProducts = new List<Product>
                {
                    new Product { Name = "Laptop Dell XPS", Price = 1500, Description = "Laptop cao cấp mỏng nhẹ" },
                    new Product { Name = "iPhone 15 Pro Max", Price = 1200, Description = "Điện thoại Apple cao cấp nhất" },
                    new Product { Name = "Samsung Galaxy S24 Ultra", Price = 1000, Description = "Điện thoại flagship Samsung" },
                    new Product { Name = "Bàn phím cơ Logitech MX", Price = 150, Description = "Bàn phím cơ không dây văn phòng" },
                    new Product { Name = "Chuột gaming Razer DeathAdder", Price = 80, Description = "Chuột gaming công thái học siêu nhạy" },
                    new Product { Name = "Màn hình LG UltraWide 34 inch", Price = 450, Description = "Màn hình cong tỷ lệ 21:9 sắc nét" },
                    new Product { Name = "Tai nghe Sony WH-1000XM5", Price = 350, Description = "Tai nghe không dây chống ồn đỉnh cao" },
                    new Product { Name = "Sạc dự phòng Anker Prime", Price = 40, Description = "Sạc nhanh dung lượng 20000mAh" },
                    new Product { Name = "Balo Peak Design Everyday", Price = 250, Description = "Balo chống nước đựng máy ảnh laptop" },
                    new Product { Name = "Cáp sạc USB-C Baseus 100W", Price = 15, Description = "Cáp sạc nhanh bọc dù siêu bền" }
                };

                foreach (var p in seedProducts)
                {
                    await _productRepository.AddAsync(p);
                }
                
                // Lấy lại danh sách sau khi đã seed
                existingProducts = await _productRepository.GetAllAsync();
            } // Đóng block if seed.

            int totalInDb = existingProducts.Count();

            // --- 1. THỬ NGHIỆM VỚI IENUMERABLE ---
            var stopwatchEnum = Stopwatch.StartNew();
            
            // Gọi Repo lấy toàn bộ sản phẩm lên Bộ nhớ (RAM)
            // LƯU Ý: GetAllAsync() trả về IEnumerable, nên toàn bộ danh sách được nạp vào RAM ngay lập tức bằng câu lệnh SELECT * FROM Products.
            IEnumerable<Product> allProductsEnumerable = await _productRepository.GetAllAsync(); 
            
            // Lọc dữ liệu TRÊN BỘ NHỚ RAM (Client-side filtering) bằng Linq to Objects.
            var filteredEnumerable = allProductsEnumerable.Where(p => p.Price > minPrice).ToList();
            
            stopwatchEnum.Stop();

            // --- 2. THỬ NGHIỆM VỚI IQUERYABLE ---
            var stopwatchQuery = Stopwatch.StartNew();
            
            // Gọi Repo lấy đối tượng IQueryable (Lúc này CHƯA có truy vấn nào được gửi tới Database!)
            IQueryable<Product> productsQueryable = _productRepository.GetProductsAsQueryable();
            
            // Áp dụng điều kiện lọc (Price > minPrice) lên IQueryable
            // LƯU Ý: Vẫn CHƯA có truy vấn nào gửi tới Database. EF Core chỉ đang tích lũy điều kiện vào cây biểu thức (Expression Tree).
            IQueryable<Product> filteredQueryable = productsQueryable.Where(p => p.Price > minPrice);
            
            // Thực thi truy vấn bằng cách gọi ToList() (Lúc này SQL Query có WHERE Price > @minPrice mới được dịch và chạy trên DB Server)
            var listQueryable = filteredQueryable.ToList();
            
            stopwatchQuery.Stop();

            // Tạo kết quả báo cáo so sánh chi tiết
            return new ComparisonResultDto
            {
                MinPriceFilterUsed = minPrice,
                EnumerableResult = new ExecutionDetails
                {
                    QueryType = "IEnumerable (Lọc trên RAM ứng dụng)",
                    Explanation = "Khi dùng IEnumerable trước khi lọc, EF Core sẽ buộc phải lấy TOÀN BỘ các dòng từ Database lên RAM thông qua lệnh SQL 'SELECT * FROM Products'. Sau đó việc lọc (Where) sẽ thực hiện cục bộ trên CPU của ứng dụng. Nếu cơ sở dữ liệu cực lớn, việc này gây lãng phí RAM, CPU và băng thông mạng nghiêm trọng.",
                    TotalItemsInDbBeforeQuery = totalInDb,
                    ItemsLoadedIntoMemory = totalInDb, // Nạp toàn bộ bảng vào RAM!
                    FinalResultCount = filteredEnumerable.Count,
                    ExecutionTimeMs = stopwatchEnum.Elapsed.TotalMilliseconds,
                    GeneratedSql = "SELECT [p].[Id], [p].[Description], [p].[Name], [p].[Price] FROM [Products] AS [p]",
                    WhereExecuted = "Bộ nhớ RAM của ứng dụng (Client-Side Filtering)"
                },
                QueryableResult = new ExecutionDetails
                {
                    QueryType = "IQueryable (Lọc trong Database Server)",
                    Explanation = "Khi sử dụng IQueryable, câu lệnh lọc (Where) sẽ được tích lũy và dịch thành SQL mệnh đề 'WHERE [p].[Price] > @minPrice'. Chỉ những bản ghi thỏa mãn điều kiện mới được tải qua mạng và nạp vào RAM ứng dụng. Giúp tối ưu tối đa bộ nhớ RAM, băng thông và tận dụng sức mạnh lập chỉ mục (Index) của Database Server.",
                    TotalItemsInDbBeforeQuery = totalInDb,
                    ItemsLoadedIntoMemory = listQueryable.Count, // Chỉ nạp các bản ghi khớp điều kiện!
                    FinalResultCount = listQueryable.Count,
                    ExecutionTimeMs = stopwatchQuery.Elapsed.TotalMilliseconds,
                    GeneratedSql = $"SELECT [p].[Id], [p].[Description], [p].[Name], [p].[Price] FROM [Products] AS [p] WHERE [p].[Price] > {minPrice}",
                    WhereExecuted = "Hệ quản trị cơ sở dữ liệu - SQL Server (Server-Side Filtering)"
                },
                CoreDifferencesSummary = "Khác biệt cơ bản: IEnumerable tải tất cả bản ghi lên bộ nhớ RAM rồi mới lọc (Client-Side). IQueryable dịch câu lệnh lọc thành câu SQL WHERE gửi xuống Database Server để lọc trước, sau đó chỉ tải kết quả đã lọc lên bộ nhớ RAM (Server-Side)."
            };
        } // Đóng block phương thức.

        public async Task<ProductDto?> GetProductByIdAsync(int id) // Triển khai phương thức lấy sản phẩm theo Id.
        { // Mở block phương thức.
            var product = await _productRepository.GetByIdAsync(id); // Gọi repository lấy Entity từ database.
            if (product == null) return null; // Nếu không tìm thấy sản phẩm trong database thì trả về null.

            return new ProductDto // Trả về đối tượng ProductDto nếu tìm thấy.
            { // Mở khởi tạo ProductDto.
                Id = product.Id, // Gán Id.
                Name = product.Name, // Gán Name.
                Price = product.Price, // Gán Price.
                Description = product.Description // Gán Description.
            }; // Đóng khởi tạo.
        } // Đóng block phương thức.

        public async Task AddProductAsync(ProductDto productDto) // Triển khai phương thức thêm sản phẩm mới.
        { // Mở block phương thức.
            var product = new Product // Chuyển đổi dữ liệu từ DTO sang Entity để có thể lưu vào database thông qua Repository.
            { // Mở khởi tạo Product.
                Name = productDto.Name, // Gán tên mới.
                Price = productDto.Price, // Gán giá mới.
                Description = productDto.Description // Gán mô tả mới.
            }; // Đóng khởi tạo Product. Dữ liệu Id sẽ tự động được sinh ra trong DB.

            await _productRepository.AddAsync(product); // Gọi phương thức của repository để lưu Entity vào database.
        } // Đóng block phương thức.

        public async Task UpdateProductAsync(ProductDto productDto) // Triển khai phương thức cập nhật sản phẩm.
        { // Mở block phương thức.
            var product = await _productRepository.GetByIdAsync(productDto.Id); // Lấy sản phẩm hiện tại từ database theo Id.
            if (product != null) // Nếu sản phẩm có tồn tại.
            { // Mở block if.
                product.Name = productDto.Name; // Cập nhật tên mới từ DTO.
                product.Price = productDto.Price; // Cập nhật giá mới.
                product.Description = productDto.Description; // Cập nhật mô tả mới.

                await _productRepository.UpdateAsync(product); // Gọi repository để lưu thay đổi xuống database.
            } // Đóng block if.
        } // Đóng block phương thức.

        public async Task DeleteProductAsync(int id) // Triển khai phương thức xóa sản phẩm.
        { // Mở block phương thức.
            await _productRepository.DeleteAsync(id); // Truyền Id cho repository thực hiện hành động xóa.
        } // Đóng block phương thức.
    } // Đóng block class.
} // Đóng block namespace.
