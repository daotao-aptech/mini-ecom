using mini_ecom.Shared;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using System;

namespace mini_ecom.Client.Services
{
    public class ProductService
    {
        private readonly HttpClient _http;

        public ProductService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Product>?> GetProducts(string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null, string? sortBy = null, string? sortOrder = null)
        {
            var uriBuilder = new StringBuilder("api/products?");
            if (!string.IsNullOrEmpty(searchTerm))
            {
                uriBuilder.Append($"searchTerm={Uri.EscapeDataString(searchTerm)}&");
            }
            if (minPrice.HasValue)
            {
                uriBuilder.Append($"minPrice={minPrice.Value}&");
            }
            if (maxPrice.HasValue)
            {
                uriBuilder.Append($"maxPrice={maxPrice.Value}&");
            }
            if (!string.IsNullOrEmpty(sortBy))
            {
                uriBuilder.Append($"sortBy={sortBy}&");
            }
            if (!string.IsNullOrEmpty(sortOrder))
            {
                uriBuilder.Append($"sortOrder={sortOrder}&");
            }

            return await _http.GetFromJsonAsync<List<Product>>(uriBuilder.ToString().TrimEnd('&', '?'));
        }

        public async Task<Product?> GetProduct(int id)
        {
            return await _http.GetFromJsonAsync<Product>($"api/products/{id}");
        }

        public async Task<List<Category>?> GetCategories()
        {
            return await _http.GetFromJsonAsync<List<Category>>("api/categories");
        }

        public async Task AddProduct(Product product)
        {
            await _http.PostAsJsonAsync("api/products", product);
        }

        public async Task UpdateProduct(Product product)
        {
            await _http.PutAsJsonAsync($"api/products/{product.Id}", product);
        }

        public async Task DeleteProduct(int id)
        {
            await _http.DeleteAsync($"api/products/{id}");
        }

        public async Task AddCategory(Category category)
        {
            await _http.PostAsJsonAsync("api/categories", category);
        }

        public async Task UpdateCategory(Category category)
        {
            await _http.PutAsJsonAsync($"api/categories/{category.Id}", category);
        }

        public async Task DeleteCategory(int id)
        {
            await _http.DeleteAsync($"api/categories/{id}");
        }

        public async Task<List<ProductAttribute>?> GetProductAttributes()
        {
            return await _http.GetFromJsonAsync<List<ProductAttribute>>("api/productattributes");
        }

        public async Task AddProductAttribute(ProductAttribute productAttribute)
        {
            await _http.PostAsJsonAsync("api/productattributes", productAttribute);
        }

        public async Task UpdateProductAttribute(ProductAttribute productAttribute)
        {
            await _http.PutAsJsonAsync($"api/productattributes/{productAttribute.Id}", productAttribute);
        }

        public async Task DeleteProductAttribute(int id)
        {
            await _http.DeleteAsync($"api/productattributes/{id}");
        }
    }
}
