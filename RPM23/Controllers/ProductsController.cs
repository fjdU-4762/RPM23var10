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
    public class ProductsController : ControllerBase
    {
        private readonly StoreDbContext _context;

        public ProductsController(StoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }

        [HttpGet("withwarehouses")]
        public async Task<ActionResult<IEnumerable<ProductWithWarehousesDTO>>> GetProductsWithWarehouses()
        {
            await _context.ProductInWarehouses.Include(pw => pw.Warehouse).LoadAsync();

            var result = await _context.Products
                .Select(p => new ProductWithWarehousesDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    ProductGroup = p.ProductGroup,
                    Manufacturer = p.Manufacturer,
                    WarehousesInfo = string.Join(", ", p.ProductInWarehouses.Select(pw => $"{pw.Warehouse.Address}({pw.Quantity})")),
                    TotalQuantity = p.ProductInWarehouses.Sum(pw => pw.Quantity)
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id) return BadRequest();
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var links = _context.ProductInWarehouses.Where(pw => pw.ProductId == id);
            _context.ProductInWarehouses.RemoveRange(links);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}