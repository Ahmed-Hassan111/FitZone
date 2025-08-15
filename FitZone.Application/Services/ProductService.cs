using FitZone.Application.Interfaces;
using FitZone.Domain.Entities;
using FitZone.Domain.Enums;
using FitZone.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitZone.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();
            return product;
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                throw new ArgumentException($"Product with id {id} not found");

            await _unitOfWork.Products.DeleteAsync(product);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _unitOfWork.Products.GetAllAsync();
        }

        public async Task<IEnumerable<Product>> GetBestSellersAsync(int count)
        {
            return await _unitOfWork.Products.GetBestSellersAsync(count);
        }

        public async Task<IEnumerable<Product>> GetFilteredProductsAsync(ProductType? type, decimal? minPrice, decimal? maxPrice, bool? bestSellersOnly, string sortBy)
        {
            return await _unitOfWork.Products.GetFilteredProductsAsync(type, minPrice, maxPrice, bestSellersOnly, sortBy);
        }

        public async Task<IEnumerable<Product>> GetLatestProductsAsync(int count)
        {
            return await _unitOfWork.Products.GetLatestProductsAsync(count);
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _unitOfWork.Products.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _unitOfWork.Products.GetProductsByPriceRangeAsync(minPrice, maxPrice);
        }

        public async Task<IEnumerable<Product>> GetProductsByTypeAsync(ProductType type)
        {
            return await _unitOfWork.Products.GetProductsByTypeAsync(type);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();
        }
    }
}