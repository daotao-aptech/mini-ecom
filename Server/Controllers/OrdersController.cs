using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mini_ecom.Server.Data;
using mini_ecom.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace mini_ecom.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly DataContext _context;

        public OrdersController(DataContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role);

        [HttpGet]
        public async Task<ActionResult<List<Order>>> GetOrders()
        {
            List<Order> orders;
            if (GetUserRole() == "Admin")
            {
                orders = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ToListAsync();
            }
            else
            {
                orders = await _context.Orders
                    .Where(o => o.UserId == GetUserId())
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ToListAsync();
            }
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            if (order.UserId != GetUserId() && GetUserRole() != "Admin")
            {
                return Unauthorized();
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<Order>> PlaceOrder(Order order)
        {
            // Ensure the order is for the current user
            order.UserId = GetUserId();
            order.OrderDate = DateTime.UtcNow;
            order.Status = "Pending"; // Initial status

            // Get cart items for the current user
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == GetUserId());

            if (cart == null || !cart.CartItems.Any())
            {
                return BadRequest("Cart is empty.");
            }

            order.TotalAmount = cart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice);

            foreach (var cartItem in cart.CartItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice
                });

                // Decrease product stock
                var product = await _context.Products.FindAsync(cartItem.ProductId);
                if (product != null)
                {
                    product.Stock -= cartItem.Quantity;
                }
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cart.CartItems); // Clear cart after placing order
            _context.Carts.Remove(cart); // Remove the cart itself

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // Only Admin can update orders
        public async Task<ActionResult> UpdateOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            var dbOrder = await _context.Orders.FindAsync(id);
            if (dbOrder == null)
            {
                return NotFound();
            }

            dbOrder.Status = order.Status; // Only allow updating status for now
            dbOrder.PaymentMethod = order.PaymentMethod; // Allow updating payment method

            _context.Entry(dbOrder).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Orders.Any(e => e.Id == id))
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
        [Authorize(Roles = "Admin")] // Only Admin can delete orders
        public async Task<ActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("revenue")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<DailyRevenue>>> GetDailyRevenue(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Orders.AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= endDate.Value);
            }

            var dailyRevenue = await query
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new DailyRevenue
                {
                    Date = g.Key,
                    TotalRevenue = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(dr => dr.Date)
                .ToListAsync();

            return Ok(dailyRevenue);
        }

        [HttpGet("bestsellers")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<BestSellingProduct>>> GetBestSellingProducts(int count = 5)
        {
            var bestSellers = await _context.OrderItems
                .Include(oi => oi.Product)
                .GroupBy(oi => oi.ProductId)
                .Select(g => new BestSellingProduct
                {
                    ProductId = g.Key,
                    ProductName = g.First().Product.Name,
                    TotalQuantitySold = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(bsp => bsp.TotalQuantitySold)
                .Take(count)
                .ToListAsync();

            return Ok(bestSellers);
        }
    }
}