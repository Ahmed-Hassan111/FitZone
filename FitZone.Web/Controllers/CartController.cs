using FitZone.Application.Interfaces;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitZone.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private const string CartSessionKey = "CartItems";

        public CartController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: Cart
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // POST: Cart/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            if (product.StockQuantity < quantity)
            {
                TempData["Error"] = "الكمية المطلوبة غير متوفرة في المخزون";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            var cart = GetCartFromSession();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                // Update quantity if product already in cart
                existingItem.Quantity += quantity;
            }
            else
            {
                // Add new item to cart
                cart.Items.Add(new CartItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    Quantity = quantity
                });
            }

            SaveCartToSession(cart);
            TempData["Success"] = "تمت إضافة المنتج إلى سلة التسوق بنجاح";
            return RedirectToAction("Index", "Cart");
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                return RedirectToAction(nameof(RemoveFromCart), new { productId });
            }

            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            if (product.StockQuantity < quantity)
            {
                TempData["Error"] = "الكمية المطلوبة غير متوفرة في المخزون";
                return RedirectToAction(nameof(Index));
            }

            var cart = GetCartFromSession();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
                SaveCartToSession(cart);
                TempData["Success"] = "تم تحديث الكمية بنجاح";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Cart/RemoveFromCart
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartFromSession();
            var itemToRemove = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (itemToRemove != null)
            {
                cart.Items.Remove(itemToRemove);
                SaveCartToSession(cart);
                TempData["Success"] = "تم إزالة المنتج من سلة التسوق بنجاح";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Cart/ClearCart
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
            TempData["Success"] = "تم تفريغ سلة التسوق بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // Helper methods
        private CartViewModel GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new CartViewModel();
            }

            try
            {
                return JsonConvert.DeserializeObject<CartViewModel>(cartJson);
            }
            catch
            {
                // If deserialization fails, return a new cart
                return new CartViewModel();
            }
        }

        private void SaveCartToSession(CartViewModel cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }
    }
}