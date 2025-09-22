using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mini_ecom.Server.Data;
using mini_ecom.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace mini_ecom.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductAttributesController : ControllerBase
    {
        private readonly DataContext _context;

        public ProductAttributesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductAttribute>>> GetProductAttributes()
        {
            var productAttributes = await _context.ProductAttributes.Include(pa => pa.Product).ToListAsync();
            return Ok(productAttributes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductAttribute>> GetProductAttribute(int id)
        {
            var productAttribute = await _context.ProductAttributes.Include(pa => pa.Product).FirstOrDefaultAsync(pa => pa.Id == id);
            if (productAttribute == null)
            {
                return NotFound();
            }
            return Ok(productAttribute);
        }

        [HttpPost]
        public async Task<ActionResult<ProductAttribute>> AddProductAttribute(ProductAttribute productAttribute)
        {
            _context.ProductAttributes.Add(productAttribute);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductAttribute), new { id = productAttribute.Id }, productAttribute);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProductAttribute(int id, ProductAttribute productAttribute)
        {
            if (id != productAttribute.Id)
            {
                return BadRequest();
            }

            _context.Entry(productAttribute).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.ProductAttributes.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProductAttribute(int id)
        {
            var productAttribute = await _context.ProductAttributes.FindAsync(id);
            if (productAttribute == null)
            {
                return NotFound();
            }

            _context.ProductAttributes.Remove(productAttribute);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
