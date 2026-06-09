using FurnitureStore.Models;

namespace FurnitureStore.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order?> GetOrderDetailsAsync(int orderId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
    }
}
