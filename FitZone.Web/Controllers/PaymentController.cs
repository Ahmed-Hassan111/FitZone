using FitZone.Application.Interfaces;
using FitZone.Domain.Entities;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace FitZone.Web.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private const string CartSessionKey = "CartItems";

        public PaymentController(IOrderService orderService, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _orderService = orderService;
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
        }

        // GET: Payment/Checkout/5
        public async Task<IActionResult> Checkout(int orderId)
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
                return RedirectToAction("Confirmation", "Order", new { id = order.Id });
            }

            var paymentViewModel = new PaymentViewModel
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                CustomerName = order.FullName,
                CustomerEmail = User.FindFirst("email")?.Value,
                CustomerPhone = order.PhoneNumber
            };

            return View(paymentViewModel);
        }

        // POST: Payment/ProcessPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _orderService.GetOrderByIdAsync(model.OrderId);
            if (order == null || order.UserId != userId)
            {
                return NotFound();
            }

            if (order.IsPaid)
            {
                TempData["Info"] = "تم دفع هذا الطلب بالفعل";
                return RedirectToAction("Confirmation", "Order", new { id = order.Id });
            }

            try
            {
                // Step 1: Get PayMob Authentication Token
                var authToken = await GetPayMobAuthToken();
                if (string.IsNullOrEmpty(authToken))
                {
                    TempData["Error"] = "فشل الاتصال ببوابة الدفع. يرجى المحاولة مرة أخرى.";
                    return View("Checkout", model);
                }

                // Step 2: Register Order in PayMob
                var orderId = await RegisterOrderInPayMob(authToken, order, model);
                if (orderId == null)
                {
                    TempData["Error"] = "فشل تسجيل الطلب في بوابة الدفع. يرجى المحاولة مرة أخرى.";
                    return View("Checkout", model);
                }

                // Step 3: Get Payment Key
                var paymentKey = await GetPaymentKey(authToken, orderId.Value, order, model);
                if (string.IsNullOrEmpty(paymentKey))
                {
                    TempData["Error"] = "فشل إنشاء مفتاح الدفع. يرجى المحاولة مرة أخرى.";
                    return View("Checkout", model);
                }

                // Step 4: Redirect to PayMob Payment Page
                var iframeUrl = $"https://accept.paymob.com/api/acceptance/iframes/{_configuration["PayMob:IframeId"]}?payment_token={paymentKey}";
                return Redirect(iframeUrl);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"حدث خطأ أثناء معالجة الدفع: {ex.Message}";
                return View("Checkout", model);
            }
        }

        // GET: Payment/Callback
        [AllowAnonymous]
        public async Task<IActionResult> Callback(string amount_cents, string created_at, string currency, string error_occured, string has_parent_transaction,
            string id, string integration_id, string is_3d_secure, string is_auth, string is_capture, string is_refunded, string is_standalone_payment,
            string is_voided, string order, string owner, string pending, string source_data_pan, string source_data_sub_type, string source_data_type,
            string success, string txn_response_code, string hmac)
        {
            // Verify HMAC for security
            if (!VerifyHmac(Request.Query))
            {
                return BadRequest("Invalid HMAC signature");
            }

            // Check if payment was successful
            if (success == "true" && error_occured == "false")
            {
                // Extract order ID from PayMob order reference
                if (int.TryParse(order, out int payMobOrderId))
                {
                    // Get our internal order ID from PayMob order ID
                    var internalOrderId = await GetInternalOrderIdFromPayMobId(payMobOrderId);
                    if (internalOrderId.HasValue)
                    {
                        // Process successful payment
                        await _orderService.ProcessPaymentAsync(internalOrderId.Value, "PayMob", id);
                        await _orderService.UpdateOrderStatusAsync(internalOrderId.Value, OrderStatus.Confirmed);

                        // Clear cart
                        HttpContext.Session.Remove(CartSessionKey);

                        TempData["Success"] = "تم الدفع بنجاح وتأكيد الطلب";
                        return RedirectToAction("Confirmation", "Order", new { id = internalOrderId.Value });
                    }
                }
            }

            TempData["Error"] = "فشلت عملية الدفع. يرجى المحاولة مرة أخرى.";
            return RedirectToAction("Index", "Home");
        }

        #region PayMob API Methods

        private async Task<string> GetPayMobAuthToken()
        {
            var apiKey = _configuration["PayMob:ApiKey"];
            var requestData = new { api_key = apiKey };

            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://accept.paymob.com/api/auth/tokens", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var responseObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                return responseObject.token;
            }

            return null;
        }

        private async Task<int?> RegisterOrderInPayMob(string authToken, Order order, PaymentViewModel model)
        {
            var requestData = new
            {
                auth_token = authToken,
                delivery_needed = false,
                amount_cents = (int)(order.TotalAmount * 100), // Convert to cents
                currency = "EGP",
                merchant_order_id = order.Id,
                items = new object[] { } // PayMob requires this field but we'll handle items in our system
            };

            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://accept.paymob.com/api/ecommerce/orders", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var responseObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                return responseObject.id;
            }

            return null;
        }

        private async Task<string> GetPaymentKey(string authToken, int payMobOrderId, Order order, PaymentViewModel model)
        {
            var requestData = new
            {
                auth_token = authToken,
                amount_cents = (int)(order.TotalAmount * 100), // Convert to cents
                expiration = 3600,
                order_id = payMobOrderId,
                billing_data = new
                {
                    apartment = "NA",
                    email = model.CustomerEmail,
                    floor = "NA",
                    first_name = model.CustomerName.Split(' ')[0],
                    street = order.ShippingAddress,
                    building = "NA",
                    phone_number = model.CustomerPhone,
                    shipping_method = "NA",
                    postal_code = "NA",
                    city = "NA",
                    country = "EG",
                    last_name = model.CustomerName.Split(' ').Length > 1 ? model.CustomerName.Split(' ')[1] : "NA",
                    state = "NA"
                },
                currency = "EGP",
                integration_id = _configuration["PayMob:IntegrationId"]
            };

            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://accept.paymob.com/api/acceptance/payment_keys", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var responseObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                return responseObject.token;
            }

            return null;
        }

        private bool VerifyHmac(IQueryCollection queryParams)
        {
            // In a real implementation, you would calculate the HMAC based on PayMob's documentation
            // and compare it with the received HMAC
            return true; // For demonstration purposes
        }

        private async Task<int?> GetInternalOrderIdFromPayMobId(int payMobOrderId)
        {
            // In a real implementation, you would look up the internal order ID based on the PayMob order ID
            // This could be stored in a database table that maps PayMob order IDs to your internal order IDs
            // For demonstration purposes, we'll assume the PayMob merchant_order_id is our internal order ID
            return payMobOrderId;
        }

        #endregion
    }

    public class PaymentViewModel
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string CardNumber { get; set; }
        public string ExpiryMonth { get; set; }
        public string ExpiryYear { get; set; }
        public string Cvv { get; set; }
    }
}