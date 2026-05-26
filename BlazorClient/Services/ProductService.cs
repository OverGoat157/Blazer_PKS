using System.Net.Http.Json;
using BlazorClient.Models;

namespace BlazorClient.Services;

public class ProductService(HttpClient http)
{
    public async Task<List<Product>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<Product>>("api/products") ?? [];

    public async Task<Product?> GetByIdAsync(int id) =>
        await http.GetFromJsonAsync<Product>($"api/products/{id}");

    public async Task<bool> CreateAsync(Product product)
    {
        var response = await http.PostAsJsonAsync("api/products", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var response = await http.PutAsJsonAsync($"api/products/{product.Id}", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await http.DeleteAsync($"api/products/{id}");
        return response.IsSuccessStatusCode;
    }
}
