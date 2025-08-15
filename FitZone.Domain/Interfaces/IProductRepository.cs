using System.Collections.Generic;
using System.Threading.Tasks;
using FitZone.Domain.Entities;
using FitZone.Domain.Enums;

namespace FitZone.Domain.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IReadOnlyList<Product>> GetBestSellersAsync(int count);
        Task<IReadOnlyList<Product>> GetProductsByTypeAsync(ProductType type);
        Task<IReadOnlyList<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<IReadOnlyList<Product>> GetLatestProductsAsync(int count);
        Task<IReadOnlyList<Product>> GetFilteredProductsAsync(ProductType? type, decimal? minPrice, decimal? maxPrice, bool? bestSellersOnly, string sortBy);
    }
}