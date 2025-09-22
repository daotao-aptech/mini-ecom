using mini_ecom.Shared;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using System;

namespace mini_ecom.Client.Services
{
    public class OrderService
    {
        private readonly HttpClient _http;

        public OrderService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Order>?> GetOrders()
        {
            return await _http.GetFromJsonAsync<List<Order>>("api/orders");
        }

        public async Task<Order?> GetOrder(int id)
        {
            return await _http.GetFromJsonAsync<Order>($"api/orders/{id}");
        }

        public async Task PlaceOrder(Order order)
        {
            await _http.PostAsJsonAsync("api/orders", order);
        }

        public async Task UpdateOrder(Order order)
        {
            await _http.PutAsJsonAsync($"api/orders/{order.Id}", order);
        }

        public async Task DeleteOrder(int id)
        {
            await _http.DeleteAsync($"api/orders/{id}");
        }

        public async Task<List<DailyRevenue>?> GetDailyRevenue(DateTime? startDate = null, DateTime? endDate = null)
        {
            var uriBuilder = new StringBuilder("api/orders/revenue?");
            if (startDate.HasValue)
            {
                uriBuilder.Append($"startDate={startDate.Value.ToString("yyyy-MM-dd")}&");
            }
            if (endDate.HasValue)
            {
                uriBuilder.Append($"endDate={endDate.Value.ToString("yyyy-MM-dd")}&");
            }
            return await _http.GetFromJsonAsync<List<DailyRevenue>>(uriBuilder.ToString().TrimEnd('&', '?'));
        }

        public async Task<List<BestSellingProduct>?> GetBestSellingProducts(int count = 5)
        {
            return await _http.GetFromJsonAsync<List<BestSellingProduct>>($"api/orders/bestsellers?count={count}");
        }
    }
}