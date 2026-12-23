using MyAPI.BLL.Interfaces;
using MyAPI.DAL.Interfaces;
using MyAPI.Domain.Entities;

namespace MyAPI.BLL.Services;

/// <summary>Coordinates product operations independently of the persistence implementation.</summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice, string? name)
    {
        return await _productRepository.GetAllAsync(page, pageSize, minPrice, maxPrice, name);
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        Product? product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new KeyNotFoundException("Produit introuvable");

        return product;
    }

    public async Task<int> CreateProductAsync(Product product)
    {
        return await _productRepository.AddAsync(product);
    }

    public async Task UpdateProductAsync(Product product)
    {
        bool updated = await _productRepository.UpdateAsync(product);

        if (!updated)
            throw new KeyNotFoundException("Produit introuvable");
    }

    public async Task DeleteProductAsync(int id)
    {
        bool deleted = await _productRepository.DeleteAsync(id);

        if (!deleted)
            throw new KeyNotFoundException("Produit introuvable");
    }
}
