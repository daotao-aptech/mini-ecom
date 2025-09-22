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
    public class CartsController : ControllerBase
    {
        private readonly DataContext _context;

        public CartsController(DataContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpGet]
        public async Task<ActionResult<Cart>> GetCart()
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == GetUserId());

            if (cart == null)
            {
                // Create a new cart if one doesn't exist for the user
                cart = new Cart { UserId = GetUserId() };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return Ok(cart);
        }

        [HttpPost("add")]
        public async Task<ActionResult<Cart>> AddToCart(CartItem cartItem)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == GetUserId());

            if (cart == null)
            {
                cart = new Cart { UserId = GetUserId() };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == cartItem.ProductId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += cartItem.Quantity;
            }
            else
            {
                var product = await _context.Products.FindAsync(cartItem.ProductId);
                if (product == null)
                {
                    return NotFound("Product not found.");
                }
                cartItem.CartId = cart.Id;
                cartItem.UnitPrice = product.Price; // Set unit price from product
                cart.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(cart);
        }

        [HttpPut("update")]
        public async Task<ActionResult<Cart>> UpdateCartItem(CartItem cartItem)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == GetUserId());

            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItem.Id);

            if (existingCartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            existingCartItem.Quantity = cartItem.Quantity;
            if (existingCartItem.Quantity <= 0)
            {
                _context.CartItems.Remove(existingCartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(cart);
        }

        [HttpDelete("remove/{cartItemId}")]
        public async Task<ActionResult<Cart>> RemoveCartItem(int cartItemId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == GetUserId());

            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);

            if (existingCartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            _context.CartItems.Remove(existingCartItem);
            await _context.SaveChangesAsync();

            return Ok(cart);
        }
    }
}
