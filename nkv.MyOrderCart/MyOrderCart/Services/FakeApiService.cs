using MyOrderCart.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace MyOrderCart.Services
{
    public class FakeApiService : IFakeApiService
    {
        public readonly HttpClient HttpClient;
        public FakeApiService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<List<Product>> GetProductsAsync(string category = null)
        {
            var path = string.IsNullOrEmpty(category) ? "/products" : $"/products/category/{category}";
            var response = await HttpClient.GetAsync(path);
            if (!response.IsSuccessStatusCode) throw new Exception("Failed to get products from API");

            var responseContent = await response.Content.ReadAsStringAsync();
            if (responseContent == null) return new List<Product>();
            return JsonConvert.DeserializeObject<List<Product>>(responseContent);
        }

        public async Task<List<Product>> GetProductsSortedAsync(bool descending)
        {
            var path = descending ? "/products?sort=desc" : "/products?sort=asc";
            var response = await HttpClient.GetAsync(path);
            if (!response.IsSuccessStatusCode) throw new Exception("Could not load the sorted product list");

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Product>>(responseContent) ?? new List<Product>();
        }

        public async Task<List<Product>> GetFirstProductsAsync()
        {
            var response = await HttpClient.GetAsync("/products?limit=8");
            if (!response.IsSuccessStatusCode) return new List<Product>();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Product>>(responseContent) ?? new List<Product>();
        }

        public async Task<Product> GetProductAsync(int id)
        {
            var response = await HttpClient.GetAsync($"/products/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Product>(responseContent);
        }
    }
}
