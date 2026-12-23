using MyAPI.BLL.Services;
using MyAPI.DAL.Repositories;
using MyAPI.Domain.Entities;

namespace MyAPI.Tests;

public class ProductServiceTests
{
    private readonly InMemoryProductRepository repository = new();
    private ProductService Service => new(repository);

    [Fact]
    public async Task ReadAndUpdatePreserveDecimalPrice()
    {
        int id = await Service.CreateProductAsync(new Product { Name = "Mead", Price = 16.25m });
        await Service.UpdateProductAsync(new Product { Id = id, Name = "Forest Mead", Price = 17.99m });
        Product result = await Service.GetProductByIdAsync(id);
        Assert.Equal("Forest Mead", result.Name);
        Assert.Equal(17.99m, result.Price);
    }

    [Fact]
    public async Task RepositoryDoesNotExposeMutableReferences()
    {
        var input = new Product { Name = "Original", Price = 10m };
        int id = await Service.CreateProductAsync(input);
        input.Name = "Modified input";
        Product copy = await Service.GetProductByIdAsync(id);
        copy.Name = "Modified result";
        Assert.Equal("Original", (await Service.GetProductByIdAsync(id)).Name);
    }

    [Fact]
    public async Task FiltersAndPaginationAreStable()
    {
        int first = await Service.CreateProductAsync(new Product { Name = "Mead", Price = 12m });
        int second = await Service.CreateProductAsync(new Product { Name = "Mead Reserve", Price = 18m });
        await Service.CreateProductAsync(new Product { Name = "Ale", Price = 6m });
        var result = await Service.GetAllProductsAsync(1, 1, 10m, 20m, "MEAD");
        Assert.Equal(second, Assert.Single(result).Id);
        result = await Service.GetAllProductsAsync(2, 1, 10m, 20m, "mead");
        Assert.Equal(first, Assert.Single(result).Id);
    }

    [Fact]
    public async Task MissingProductsRaiseExplicitDomainErrors()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Service.GetProductByIdAsync(42));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Service.UpdateProductAsync(new Product { Id = 42 }));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Service.DeleteProductAsync(42));
    }

    [Fact]
    public async Task DeleteRemovesProductFromSubsequentQueries()
    {
        int id = await Service.CreateProductAsync(new Product { Name = "Temporary", Price = 1m });
        await Service.DeleteProductAsync(id);
        Assert.Empty(await Service.GetAllProductsAsync(1, 10, null, null, null));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Service.GetProductByIdAsync(id));
    }
}
