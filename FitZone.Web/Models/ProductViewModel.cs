using FitZone.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(100, ErrorMessage = "يجب أن يكون اسم المنتج بين {2} و {1} حرف", MinimumLength = 3)]
        public string Name { get; set; }

        [Required(ErrorMessage = "وصف المنتج مطلوب")]
        [StringLength(1000, ErrorMessage = "يجب أن يكون وصف المنتج بين {2} و {1} حرف", MinimumLength = 10)]
        public string Description { get; set; }

        [Required(ErrorMessage = "سعر المنتج مطلوب")]
        [Range(1, 100000, ErrorMessage = "يجب أن يكون السعر بين {1} و {2}")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "الكمية المتوفرة مطلوبة")]
        [Range(0, 10000, ErrorMessage = "يجب أن تكون الكمية بين {1} و {2}")]
        public int StockQuantity { get; set; }

        public string ImageUrl { get; set; }

        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage = "نوع المنتج مطلوب")]
        public ProductType Type { get; set; }

        public bool IsBestSeller { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<ReviewViewModel> Reviews { get; set; }

        public double AverageRating
        {
            get
            {
                if (Reviews == null || Reviews.Count == 0)
                    return 0;

                return Reviews.Average(r => r.Rating);
            }
        }
    }

    public class ProductFilterViewModel
    {
        public ProductType? Type { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? BestSellersOnly { get; set; }
        public string SortBy { get; set; }
    }
}