using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPM23.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RPM23.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductInWarehouseController : ControllerBase
    {
        private readonly StoreDbContext _context;

        public ProductInWarehouseController(StoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductInWarehouse>>> GetAll()
        {
            return await _context.ProductInWarehouses.ToListAsync();
        }

        [HttpGet("byproduct/{productId}")]
        public async Task<ActionResult<IEnumerable<ProductInWarehouse>>> GetByProduct(int productId)
        {
            var list = await _context.ProductInWarehouses
                .Include(pw => pw.Warehouse)
                .Where(pw => pw.ProductId == productId)
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("bywarehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<ProductInWarehouse>>> GetByWarehouse(int warehouseId)
        {
            var list = await _context.ProductInWarehouses
                .Include(pw => pw.Product)
                .Where(pw => pw.WarehouseId == warehouseId)
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult<ProductInWarehouse>> Post(ProductInWarehouse link)
        {
            _context.ProductInWarehouses.Add(link);
            await _context.SaveChangesAsync();
            return Ok(link);
        }

        [HttpPut("{warehouseId}/{productId}")]
        public async Task<IActionResult> Put(int warehouseId, int productId, ProductInWarehouse link)
        {
            if (warehouseId != link.WarehouseId || productId != link.ProductId)
                return BadRequest();

            var existing = await _context.ProductInWarehouses
                .FirstOrDefaultAsync(pw => pw.WarehouseId == warehouseId && pw.ProductId == productId);

            if (existing == null) return NotFound();

            existing.Quantity = link.Quantity;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{warehouseId}/{productId}")]
        public async Task<IActionResult> Delete(int warehouseId, int productId)
        {
            var link = await _context.ProductInWarehouses
                .FirstOrDefaultAsync(pw => pw.WarehouseId == warehouseId && pw.ProductId == productId);

            if (link == null) return NotFound();

            _context.ProductInWarehouses.Remove(link);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}