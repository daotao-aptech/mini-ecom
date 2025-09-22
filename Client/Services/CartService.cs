using mini_ecom.Shared;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace mini_ecom.Client.Services
{
    public class CartService
    {
        private readonly HttpClient _http;

        public CartService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Cart?> GetCart()
        {
            return await _http.GetFromJsonAsync<Cart>("api/carts");
        }

        public async Task AddToCart(CartItem cartItem)
        {
            await _http.PostAsJsonAsync("api/carts/add", cartItem);
        }

        public async Task UpdateCartItem(CartItem cartItem)
        {
            await _http.PutAsJsonAsync("api/carts/update", cartItem);
        }

        public async Task RemoveCartItem(int cartItemId)
        {
            await _http.DeleteAsync($"api/carts/remove/{cartItemId}");
        }
    }
}
