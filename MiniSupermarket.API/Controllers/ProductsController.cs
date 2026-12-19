using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến: /api/products
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Lấy toàn bộ danh sách sản phẩm kèm tên Nhóm hàng (Eager Loading .Include)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(products);
        }

        // 2. Lấy chi tiết sản phẩm theo ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            return Ok(new
            {
                product.ProductId,
                product.Barcode,
                product.ProductName,
                product.Price,
                product.StockQuantity,
                product.CategoryId,
                CategoryName = product.Category?.CategoryName ?? string.Empty
            });
        }

        // 3. Tra cứu nhanh sản phẩm theo mã vạch Barcode phục vụ Quầy POS (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == barcode);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            }

            return Ok(new
            {
                product.ProductId,
                product.Barcode,
                product.ProductName,
                product.Price,
                product.StockQuantity,
                product.CategoryId,
                CategoryName = product.Category?.CategoryName ?? string.Empty
            });
        }

        // 4. Tìm kiếm sản phẩm theo mã vạch / tên và lọc theo nhóm hàng (GET /api/products/search?keyword=...&categoryId=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword, [FromQuery] int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var result = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(result);
        }

        // 5. Thêm mới sản phẩm vào kho (Chỉ Admin và Warehouse)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProd)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == newProd.Barcode))
            {
                return Conflict(new { message = "Mã vạch sản phẩm này đã tồn tại trong kho!" });
            }

            newProd.ProductId = 0;
            _context.Products.Add(newProd);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProd.ProductId }, newProd);
        }

        // 6. Cập nhật thông tin sản phẩm & tồn kho (Chỉ Admin và Warehouse)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProd)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var prod = await _context.Products.FindAsync(id);
            if (prod == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == updateProd.Barcode && p.ProductId != id))
            {
                return Conflict(new { message = "Mã vạch này đã thuộc về sản phẩm khác!" });
            }

            prod.Barcode = updateProd.Barcode;
            prod.ProductName = updateProd.ProductName;
            prod.Price = updateProd.Price;
            prod.StockQuantity = updateProd.StockQuantity;
            prod.CategoryId = updateProd.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. Xóa sản phẩm khỏi kho (Admin và Warehouse)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var prod = await _context.Products.FindAsync(id);
            if (prod == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            _context.Products.Remove(prod);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
