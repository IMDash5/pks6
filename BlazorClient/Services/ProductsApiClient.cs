using System.Net.Http.Json;
using BlazorClient.Models;

namespace BlazorClient.Services;

public sealed class ProductsApiClient(HttpClient http)
{
    public async Task<List<Product>> GetAllAsync(CancellationToken ct = default)
    {
        return await http.GetFromJsonAsync<List<Product>>("api/products", ct) ?? [];
    }

    public async Task<Product> CreateAsync(ProductCreateUpdateDto dto, CancellationToken ct = default)
    {
        var resp = await http.PostAsJsonAsync("api/products", dto, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<Product>(cancellationToken: ct))!;
    }

    public async Task<Product> UpdateAsync(int id, ProductCreateUpdateDto dto, CancellationToken ct = default)
    {
        var resp = await http.PutAsJsonAsync($"api/products?id={id}", dto, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<Product>(cancellationToken: ct))!;
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var resp = await http.DeleteAsync($"api/products?id={id}", ct);
        resp.EnsureSuccessStatusCode();
    }
}

