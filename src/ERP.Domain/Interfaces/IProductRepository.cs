using ERP.Domain.Entities;

namespace ERP.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product> GetBySkuAsync(string sku);
    Task<bool> SkuExistsAsync(string sku);
    Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
}