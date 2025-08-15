using FitZone.Domain.Entities;
using FitZone.Domain.Enums;
using FitZone.Domain.Interfaces;
using FitZone.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitZone.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Product>> GetBestSellersAsync(int count)
        {
            return await _context.Products
                .Where(p => p.IsBestSeller)
                .OrderByDescending(p => p.OrderItems.Sum(oi => oi.Quantity))
                .Take(count)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Product>> GetFilteredProductsAsync(ProductType? type, decimal? minPrice, decimal? maxPrice, bool? bestSellersOnly, string sortBy)
        {
            var query = _context.Products.AsQueryable();

            // Apply filters
            if (type.HasValue)
            {
                query = query.Where(p => p.Type == type.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            if (bestSellersOnly.HasValue && bestSellersOnly.Value)
            {
                query = query.Where(p => p.IsBestSeller);
            }

            // Apply sorting
            switch (sortBy?.ToLower())
            {
                case "price_asc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case "newest":
                    query = query.OrderByDescending(p => p.CreatedAt);
                    break;
                case "name":
                    query = query.OrderBy(p => p.Name);
                    break;
                default:
                    query = query.OrderBy(p => p.Id);
                    break;
            }

            return await query.ToListAsync();
        }

        public async Task<IReadOnlyList<Product>> GetLatestProductsAsync(int count)
        {
            return await _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Products
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .OrderBy(p => p.Price)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Product>> GetProductsByTypeAsync(ProductType type)
        {
            return await _context.Products
                .Where(p => p.Type == type)
                .ToListAsync();
        }
    }
}