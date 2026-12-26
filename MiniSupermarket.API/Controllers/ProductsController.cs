using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin,Warehouse,Cashier")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public ProductsController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Products.AsNoTracking().OrderBy(p => p.ProductId).ToListAsync());

        // Bài tập 1: Eager Loading - sản phẩm kèm tên nhóm hàng (+ cảnh báo sắp hết hàng)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var list = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Unit,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    p.CategoryId,
                    CategoryName = p.Category!.CategoryName
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _context.Products.Include(x => x.Category).AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductId == id);
            if (p == null) return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            return Ok(p);
        }

        // Tra cứu theo mã vạch (quét tại quầy POS)
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var p = await _context.Products.Include(x => x.Category).AsNoTracking()
                .FirstOrDefaultAsync(x => x.Barcode == barcode);
            if (p == null) return NotFound(new { message = "Không tìm thấy mã vạch này!" });
            return Ok(p);
        }

        // Lọc theo nhóm hàng
        [HttpGet("by-category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
            => Ok(await _context.Products.AsNoTracking().Where(p => p.CategoryId == categoryId).ToListAsync());

        // Danh sách hàng sắp hết (tồn <= 20)
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
            => Ok(await _context.Products.AsNoTracking().Where(p => p.StockQuantity <= 20)
                .OrderBy(p => p.StockQuantity).ToListAsync());

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            if (await _context.Products.AnyAsync(p => p.Barcode == product.Barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            product.ProductId = 0;
            product.Category = null;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updated)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            if (await _context.Products.AnyAsync(x => x.Barcode == updated.Barcode && x.ProductId != id))
                return Conflict(new { message = "Mã vạch đã thuộc sản phẩm khác!" });

            p.Barcode = updated.Barcode;
            p.ProductName = updated.ProductName;
            p.Unit = updated.Unit;
            p.Price = updated.Price;
            p.StockQuantity = updated.StockQuantity;
            p.CategoryId = updated.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id))
                return Conflict(new { message = "Sản phẩm đã có trong hóa đơn, không thể xóa!" });

            _context.Products.Remove(p);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
