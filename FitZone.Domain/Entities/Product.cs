using System;
using System.Collections.Generic;
using FitZone.Domain.Enums;

namespace FitZone.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public ProductType Type { get; set; }
        public bool IsBestSeller { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }

        public Product()
        {
            Reviews = new List<Review>();
            OrderItems = new List<OrderItem>();
            CreatedAt = DateTime.Now;
        }
    }
}