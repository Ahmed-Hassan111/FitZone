using FitZone.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitZone.Application.Interfaces
{
    public interface IOrderService
    {
        Task<Order> GetOrderByIdAsync(int id);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
        Task<Order> CreateOrderAsync(Order order, List<OrderItem> items);
        Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<bool> ProcessPaymentAsync(int orderId, string paymentMethod, string transactionId);
    }
}