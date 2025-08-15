using FitZone.Domain.Entities;
using FitZone.Domain.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitZone.Application.Interfaces
{
    public interface IProductService
    {
        Task<Product> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<IEnumerable<Product>> GetBestSellersAsync(int count);
        Task<IEnumerable<Product>> GetProductsByTypeAsync(ProductType type);
        Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<IEnumerable<Product>> GetLatestProductsAsync(int count);
        Task<IEnumerable<Product>> GetFilteredProductsAsync(ProductType? type, decimal? minPrice, decimal? maxPrice, bool? bestSellersOnly, string sortBy);
        Task<Product> CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}