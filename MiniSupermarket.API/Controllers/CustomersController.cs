using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public CustomersController(SupermarketDbContext context) => _context = context;

        // GET /api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync());

        // GET /api/customers/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(customer);
        }

        // GET /api/customers/search?keyword=...  (theo tên hoặc số điện thoại)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });

            var result = await _context.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
                .ToListAsync();
            return Ok(result);
        }

        // POST /api/customers
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber))
                return Conflict(new { message = "Số điện thoại đã được đăng ký!" });

            newCustomer.CustomerId = 0;
            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // PUT /api/customers/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updated)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });

            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == updated.PhoneNumber && c.CustomerId != id))
                return Conflict(new { message = "Số điện thoại đã thuộc về khách hàng khác!" });

            customer.CustomerName = updated.CustomerName;
            customer.PhoneNumber = updated.PhoneNumber;
            customer.Address = updated.Address;
            customer.RewardPoints = updated.RewardPoints;
            customer.MembershipRank = updated.MembershipRank;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/customers/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });

            if (await _context.Orders.AnyAsync(o => o.CustomerId == id))
                return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa!" });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
