using FurnitureStore.Models;
using FurnitureStore.Models.Enums;
using FurnitureStore.ViewModels;

namespace FurnitureStore.Services.Interfaces
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(string userId, CheckoutViewModel model);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
        Task<Order?> GetOrderDetailsAsync(int orderId);
        Task UpdateStatusAsync(int orderId, OrderStatus status);
    }
}
