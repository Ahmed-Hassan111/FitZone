using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public bool IsPaid { get; set; }
        public List<OrderItemViewModel> OrderItems { get; set; }
    }

    public class OrderItemViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(100, ErrorMessage = "يجب أن يكون الاسم بين {2} و {1} حرف", MinimumLength = 3)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "يجب أن يكون العنوان بين {2} و {1} حرف", MinimumLength = 10)]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "يجب أن يكون رقم الهاتف 11 رقم")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "طريقة الدفع مطلوبة")]
        public string PaymentMethod { get; set; }

        public List<CartItemViewModel> CartItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}