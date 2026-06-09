using FurnitureStore.Models;
using FurnitureStore.Models.Enums;
using FurnitureStore.Repositories.Interfaces;
using FurnitureStore.Services.Interfaces;
using FurnitureStore.ViewModels;
using Microsoft.Extensions.Logging;

namespace FurnitureStore.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IUnitOfWork unitOfWork, ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<int> CreateOrderAsync(string userId, CheckoutViewModel model)
        {
            // 1. Получаем товары из корзины (включая связанные сущности Product)
            var cartItems = (await _unitOfWork.CartItems.GetUserCartAsync(userId)).ToList();
            if (!cartItems.Any())
            {
                throw new InvalidOperationException("Невозможно оформить заказ: корзина пуста.");
            }

            decimal totalAmount = 0;
            var order = new Order
            {
                UserId = userId,
                ShippingAddress = model.ShippingAddress,
                Phone = model.Phone,
                Status = OrderStatus.Pending,
                OrderDate = DateTime.UtcNow
            };

            // 2. Валидация остатков и формирование позиций заказа
            foreach (var cartItem in cartItems)
            {
                var product = cartItem.Product;
                if (product == null)
                {
                    throw new KeyNotFoundException("Товар не найден в системе.");
                }

                if (product.StockQuantity < cartItem.Quantity)
                {
                    throw new InvalidOperationException($"Недостаточно товара на складе для позиции: {product.Name}. Доступно: {product.StockQuantity}");
                }

                // Расчет стоимости с учетом скидки
                decimal unitPrice = product.DiscountPrice.HasValue && product.DiscountPrice.Value > 0
                    ? product.DiscountPrice.Value
                    : product.Price;

                totalAmount += unitPrice * cartItem.Quantity;

                // Списание остатков
                product.StockQuantity -= cartItem.Quantity;
                _unitOfWork.Products.Update(product);

                // Добавление позиции в заказ
                order.Items.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = unitPrice
                });
            }

            order.TotalAmount = totalAmount;

            // 3. Сохранение заказа и очистка корзины
            await _unitOfWork.Orders.AddAsync(order);

            foreach (var cartItem in cartItems)
            {
                _unitOfWork.CartItems.Remove(cartItem);
            }

            // Благодаря паттерну Unit of Work, SaveChangesAsync оборачивает операцию в транзакцию БД на уровне EF Core. 
            // Если упадет любой из шагов (или БД вернет ошибку), транзакция не зафиксируется, произойдет автоматический откат.
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Заказ #{OrderId} успешно оформлен для пользователя {UserId}.", order.Id, userId);
            return order.Id;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
            => await _unitOfWork.Orders.GetUserOrdersAsync(userId);

        public async Task<Order?> GetOrderDetailsAsync(int orderId)
            => await _unitOfWork.Orders.GetOrderDetailsAsync(orderId);

        public async Task UpdateStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                _unitOfWork.Orders.Update(order);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}

//using FurnitureStore.Models;
//using FurnitureStore.Models.Enums;
//using FurnitureStore.Repositories.Interfaces;
//using FurnitureStore.Services.Interfaces;
//using FurnitureStore.ViewModels;

//namespace FurnitureStore.Services
//{
//    public class OrderService : IOrderService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly ILogger<OrderService> _logger;

//        public OrderService(IUnitOfWork unitOfWork, ILogger<OrderService> logger)
//        {
//            _unitOfWork = unitOfWork;
//            _logger = logger;
//        }

//        public async Task<int> CreateOrderAsync(string userId, CheckoutViewModel model)
//        {
//            var cartItems = (await _unitOfWork.CartItems.GetUserCartAsync(userId)).ToList();

//            if (!cartItems.Any())
//                throw new Exception("Cart is empty.");

//            decimal total = 0;
//            var order = new Order
//            {
//                UserId = userId,
//                ShippingAddress = model.ShippingAddress,
//                Phone = model.Phone,
//                Status = OrderStatus.Pending
//            };

//            foreach (var item in cartItems)
//            {
//                if (item.Quantity > item.Product.StockQuantity)
//                    throw new Exception($"Insufficient stock for product: {item.Product.Name}");

//                var price = item.Product.DiscountPrice ?? item.Product.Price;
//                total += price * item.Quantity;

//                order.Items.Add(new OrderItem
//                {
//                    ProductId = item.ProductId,
//                    Quantity = item.Quantity,
//                    UnitPrice = price
//                });

//                item.Product.StockQuantity -= item.Quantity;
//            }

//            order.TotalAmount = total;
//            await _unitOfWork.Orders.AddAsync(order);

//            foreach (var item in cartItems)
//            {
//                _unitOfWork.CartItems.Remove(item);
//            }

//            await _unitOfWork.SaveChangesAsync();
//            _logger.LogInformation("Order {OrderId} created for user {UserId}", order.Id, userId);

//            return order.Id;
//        }

//        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
//            => await _unitOfWork.Orders.GetUserOrdersAsync(userId);

//        public async Task<Order?> GetOrderDetailsAsync(int orderId)
//            => await _unitOfWork.Orders.GetOrderDetailsAsync(orderId);

//        public async Task UpdateStatusAsync(int orderId, OrderStatus status)
//        {
//            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
//            if (order == null) return;

//            order.Status = status;
//            _unitOfWork.Orders.Update(order);
//            await _unitOfWork.SaveChangesAsync();
//        }
//    }
//}
