using MyAPI.DAL.Interfaces;
using MyAPI.Domain.Entities;

namespace MyAPI.DAL.Repositories;

// Deliberately ephemeral demo storage, registered only when DemoMode is enabled.
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly object gate = new();
    private readonly Dictionary<int, Product> products = new();
    private int nextId = 1;

    // Copy at the storage boundary: callers may mutate Product without mutating stored state.
    private static Product Copy(Product product) =>
        new() { Id = product.Id, Name = product.Name, Price = product.Price };

    public Task<List<Product>> GetAllAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice, string? name)
    {
        lock (gate)
        {
            return Task.FromResult(products.Values
                .Where(p => (!minPrice.HasValue || p.Price >= minPrice)
                    && (!maxPrice.HasValue || p.Price <= maxPrice)
                    && (string.IsNullOrWhiteSpace(name) || p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).Select(Copy).ToList());
        }
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        lock (gate)
            return Task.FromResult(products.TryGetValue(id, out var item) ? Copy(item) : null);
    }

    public Task<int> AddAsync(Product product)
    {
        lock (gate)
        {
            var copy = Copy(product);
            copy.Id = nextId++;
            products.Add(copy.Id, copy);
            return Task.FromResult(copy.Id);
        }
    }

    public Task<bool> UpdateAsync(Product product)
    {
        lock (gate)
        {
            if (!products.ContainsKey(product.Id)) return Task.FromResult(false);
            products[product.Id] = Copy(product);
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (gate) return Task.FromResult(products.Remove(id));
    }
}
