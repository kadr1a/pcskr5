using System.Net.Http.Json;
using ProductStore.Shared.Models;

namespace ProductStore.Client.Services;

public class ProductService
{
    private readonly HttpClient _http;

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        var products = await _http.GetFromJsonAsync<List<Product>>("api/products");
        return products ?? new List<Product>();
    }

    public async Task<Product?> CreateProductAsync(Product product)
    {
        var response = await _http.PostAsJsonAsync("api/products", product);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<Product>();
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        var response = await _http.PutAsJsonAsync("api/products", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/products?id={id}");
        return response.IsSuccessStatusCode;
    }
}
