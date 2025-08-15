using FitZone.Application.Interfaces;
using FitZone.Domain.Entities;
using FitZone.Domain.Enums;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FitZone.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: Product
        public async Task<IActionResult> Index(ProductFilterViewModel filter)
        {
            var products = await _productService.GetFilteredProductsAsync(
                filter.Type,
                filter.MinPrice,
                filter.MaxPrice,
                filter.BestSellersOnly,
                filter.SortBy);

            var productViewModels = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                Type = p.Type,
                IsBestSeller = p.IsBestSeller,
                CreatedAt = p.CreatedAt,
                Reviews = p.Reviews?.Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    UserName = r.User?.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList() ?? new List<ReviewViewModel>()
            }).ToList();

            ViewBag.Filter = filter;
            return View(productViewModels);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var productViewModel = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                Type = product.Type,
                IsBestSeller = product.IsBestSeller,
                CreatedAt = product.CreatedAt,
                Reviews = product.Reviews?.Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    UserName = r.User?.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList() ?? new List<ReviewViewModel>()
            };

            return View(productViewModel);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (productViewModel.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + productViewModel.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Ensure directory exists
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await productViewModel.ImageFile.CopyToAsync(fileStream);
                    }

                    productViewModel.ImageUrl = "/images/products/" + uniqueFileName;
                }

                var product = new Product
                {
                    Name = productViewModel.Name,
                    Description = productViewModel.Description,
                    Price = productViewModel.Price,
                    StockQuantity = productViewModel.StockQuantity,
                    ImageUrl = productViewModel.ImageUrl,
                    Type = productViewModel.Type,
                    IsBestSeller = productViewModel.IsBestSeller,
                    CreatedAt = DateTime.Now
                };

                await _productService.CreateProductAsync(product);
                return RedirectToAction(nameof(Index));
            }
            return View(productViewModel);
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var productViewModel = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                Type = product.Type,
                IsBestSeller = product.IsBestSeller,
                CreatedAt = product.CreatedAt
            };

            return View(productViewModel);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel productViewModel)
        {
            if (id != productViewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Handle image upload
                if (productViewModel.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + productViewModel.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Ensure directory exists
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await productViewModel.ImageFile.CopyToAsync(fileStream);
                    }

                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(productViewModel.ImageUrl))
                    {
                        string oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", productViewModel.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    productViewModel.ImageUrl = "/images/products/" + uniqueFileName;
                }

                try
                {
                    var product = await _productService.GetProductByIdAsync(id);
                    if (product == null)
                    {
                        return NotFound();
                    }

                    product.Name = productViewModel.Name;
                    product.Description = productViewModel.Description;
                    product.Price = productViewModel.Price;
                    product.StockQuantity = productViewModel.StockQuantity;
                    if (!string.IsNullOrEmpty(productViewModel.ImageUrl))
                    {
                        product.ImageUrl = productViewModel.ImageUrl;
                    }
                    product.Type = productViewModel.Type;
                    product.IsBestSeller = productViewModel.IsBestSeller;

                    await _productService.UpdateProductAsync(product);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    // Log the error
                    ModelState.AddModelError("", "حدث خطأ أثناء تحديث المنتج. يرجى المحاولة مرة أخرى.");
                }
            }
            return View(productViewModel);
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var productViewModel = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                Type = product.Type,
                IsBestSeller = product.IsBestSeller,
                CreatedAt = product.CreatedAt
            };

            return View(productViewModel);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Delete product image if exists
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            await _productService.DeleteProductAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Type/{type}
        public async Task<IActionResult> Type(ProductType type)
        {
            var products = await _productService.GetProductsByTypeAsync(type);
            var productViewModels = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                Type = p.Type,
                IsBestSeller = p.IsBestSeller,
                CreatedAt = p.CreatedAt,
                Reviews = p.Reviews?.Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    UserName = r.User?.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList() ?? new List<ReviewViewModel>()
            }).ToList();

            ViewBag.ProductType = type;
            return View("Index", productViewModels);
        }

        // GET: Product/BestSellers
        public async Task<IActionResult> BestSellers()
        {
            var products = await _productService.GetBestSellersAsync(12);
            var productViewModels = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                Type = p.Type,
                IsBestSeller = p.IsBestSeller,
                CreatedAt = p.CreatedAt,
                Reviews = p.Reviews?.Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    UserName = r.User?.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList() ?? new List<ReviewViewModel>()
            }).ToList();

            ViewBag.Title = "المنتجات الأكثر مبيعاً";
            return View("Index", productViewModels);
        }
    }
}