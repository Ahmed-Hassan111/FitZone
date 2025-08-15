using FitZone.Application.Interfaces;
using FitZone.Domain.Entities;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitZone.Web.Controllers
{
    [Authorize] // Ensure user is logged in
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private const string CartSessionKey = "CartItems";

        public OrderController(IOrderService orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        // GET: Order/History
        public async Task<IActionResult> History()
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = await _orderService.GetUserOrdersAsync(userId);
            var orderViewModels = orders.Select(o => new OrderViewModel
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                IsPaid = o.IsPaid,
                OrderItems = o.OrderItems.Select(oi => new OrderItemViewModel
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name,
                    ProductImageUrl = oi.Product?.ImageUrl,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice
                }).ToList()
            }).ToList();

            return View(orderViewModels);
        }

        // GET: Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null || order.UserId != userId)
            {
                return NotFound();
            }

            var orderViewModel = new OrderViewModel
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                IsPaid = order.IsPaid,
                OrderItems = order.OrderItems.Select(oi => new OrderItemViewModel
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name,
                    ProductImageUrl = oi.Product?.ImageUrl,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice
                }).ToList()
            };

            return View(orderViewModel);
        }

        // GET: Order/Checkout
        public IActionResult Checkout()
        {
            var cart = GetCartFromSession();
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "سلة التسوق فارغة";
                return RedirectToAction("Index", "Cart");
            }

            var checkoutViewModel = new CheckoutViewModel
            {
                CartItems = cart.Items,
                TotalAmount = cart.TotalAmount
            };

            return View(checkoutViewModel);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel checkoutViewModel)
        {
            if (!ModelState.IsValid)
            {
                var cart = GetCartFromSession();
                checkoutViewModel.CartItems = cart.Items;
                checkoutViewModel.TotalAmount = cart.TotalAmount;
                return View(checkoutViewModel);
            }

            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCartFromSession();
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "سلة التسوق فارغة";
                return RedirectToAction("Index", "Cart");
            }

            // Validate stock availability
            foreach (var item in cart.Items)
            {
                var product = await _productService.GetProductByIdAsync(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = $"المنتج {item.ProductName} غير متوفر بالكمية المطلوبة";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Create order
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = cart.TotalAmount,
                Status = OrderStatus.Pending,
                IsPaid = false,
                ShippingAddress = checkoutViewModel.ShippingAddress,
                PhoneNumber = checkoutViewModel.PhoneNumber,
                FullName = checkoutViewModel.FullName
            };

            // Create order items
            var orderItems = cart.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            }).ToList();

            try
            {
                // Create order with items
                var createdOrder = await _orderService.CreateOrderAsync(order, orderItems);

                // Process payment based on selected method
                if (checkoutViewModel.PaymentMethod == "CashOnDelivery")
                {
                    // For cash on delivery, just update the order status
                    await _orderService.UpdateOrderStatusAsync(createdOrder.Id, OrderStatus.Confirmed);
                    
                    // Clear cart
                    HttpContext.Session.Remove(CartSessionKey);
                    
                    TempData["Success"] = "تم إنشاء الطلب بنجاح. سيتم الدفع عند الاستلام.";
                    return RedirectToAction(nameof(Confirmation), new { id = createdOrder.Id });
                }
                else if (checkoutViewModel.PaymentMethod == "CreditCard")
                {
                    // For credit card, redirect to payment page
                    return RedirectToAction(nameof(Payment), new { id = createdOrder.Id });
                }
                else
                {
                    ModelState.AddModelError("", "طريقة الدفع غير صالحة");
                    checkoutViewModel.CartItems = cart.Items;
                    checkoutViewModel.TotalAmount = cart.TotalAmount;
                    return View(checkoutViewModel);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"حدث خطأ أثناء إنشاء الطلب: {ex.Message}");
                checkoutViewModel.CartItems = cart.Items;
                checkoutViewModel.TotalAmount = cart.TotalAmount;
                return View(checkoutViewModel);
            }
        }

        // GET: Order/Payment/5
        public async Task<IActionResult> Payment(int id)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null || order.UserId != userId)
            {
                return NotFound();
            }

            if (order.IsPaid)
            {
                TempData["Info"] = "تم دفع هذا الطلب بالفعل";
                return RedirectToAction(nameof(Confirmation), new { id = order.Id });
            }

            ViewBag.OrderId = order.Id;
            ViewBag.TotalAmount = order.TotalAmount;
            
            // In a real application, you would integrate with a payment gateway here
            // For this example, we'll just show a simple form
            
            return View();
        }

        // POST: Order/ProcessPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int orderId, string cardNumber, string expiryDate, string cvv)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null || order.UserId != userId)
            {
                return NotFound();
            }

            if (order.IsPaid)
            {
                TempData["Info"] = "تم دفع هذا الطلب بالفعل";
                return RedirectToAction(nameof(Confirmation), new { id = order.Id });
            }

            // In a real application, you would process the payment with a payment gateway
            // For this example, we'll just simulate a successful payment
            
            try
            {
                // Generate a fake transaction ID
                string transactionId = Guid.NewGuid().ToString();
                
                // Process payment
                bool paymentSuccess = await _orderService.ProcessPaymentAsync(orderId, "CreditCard", transactionId);
                
                if (paymentSuccess)
                {
                    // Update order status
                    await _orderService.UpdateOrderStatusAsync(orderId, OrderStatus.Confirmed);
                    
                    // Clear cart
                    HttpContext.Session.Remove(CartSessionKey);
                    
                    TempData["Success"] = "تم الدفع بنجاح وتأكيد الطلب";
                    return RedirectToAction(nameof(Confirmation), new { id = orderId });
                }
                else
                {
                    TempData["Error"] = "فشلت عملية الدفع. يرجى المحاولة مرة أخرى.";
                    return RedirectToAction(nameof(Payment), new { id = orderId });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"حدث خطأ أثناء معالجة الدفع: {ex.Message}";
                return RedirectToAction(nameof(Payment), new { id = orderId });
            }
        }

        // GET: Order/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null || order.UserId != userId)
            {
                return NotFound();
            }

            var orderViewModel = new OrderViewModel
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                IsPaid = order.IsPaid,
                OrderItems = order.OrderItems.Select(oi => new OrderItemViewModel
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name,
                    ProductImageUrl = oi.Product?.ImageUrl,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice
                }).ToList()
            };

            return View(orderViewModel);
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
    }
}