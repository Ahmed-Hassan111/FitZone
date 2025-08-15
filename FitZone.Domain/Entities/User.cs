using System;
using System.Collections.Generic;

namespace FitZone.Domain.Entities
{
    public class User
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Review> Reviews { get; set; }

        public User()
        {
            Orders = new List<Order>();
            Reviews = new List<Review>();
            CreatedAt = DateTime.Now;
        }
    }
}