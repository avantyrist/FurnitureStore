using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using FurnitureStore.Services.Interfaces;

namespace FurnitureStore.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddToCartAsync(string userId, int productId, int quantity)
        {
            if (quantity <= 0) return;

            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null)
            {
                throw new KeyNotFoundException("Добавляемый товар не найден.");
            }

            // Если товара на складе вообще нет, пресекаем операцию сразу
            if (product.StockQuantity <= 0)
            {
                throw new InvalidOperationException("Товара нет в наличии на складе.");
            }

            var existingItem = await _unitOfWork.CartItems.GetByUserAndProductAsync(userId, productId);

            if (existingItem != null)
            {
                // Товар уже есть: увеличиваем количество
                int targetQuantity = existingItem.Quantity + quantity;

                // Ограничиваем остатком на складе
                existingItem.Quantity = targetQuantity > product.StockQuantity
                    ? product.StockQuantity
                    : targetQuantity;

                _unitOfWork.CartItems.Update(existingItem);
            }
            else
            {
                // Товара нет в корзине: создаем новую запись с ограничением по складу
                int initialQuantity = quantity > product.StockQuantity
                    ? product.StockQuantity
                    : quantity;

                var newItem = new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = initialQuantity
                };

                await _unitOfWork.CartItems.AddAsync(newItem);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<CartItem>> GetUserCartAsync(string userId)
            => await _unitOfWork.CartItems.GetUserCartAsync(userId);

        public async Task UpdateQuantityAsync(string userId, int cartItemId, int quantity)
        {
            var item = await _unitOfWork.CartItems.GetUserCartItemAsync(userId, cartItemId);
            if (item == null) return;

            if (quantity < 1) quantity = 1;
            if (quantity > item.Product.StockQuantity) quantity = item.Product.StockQuantity;

            item.Quantity = quantity;
            _unitOfWork.CartItems.Update(item);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveItemAsync(string userId, int cartItemId)
        {
            var item = await _unitOfWork.CartItems.GetUserCartItemAsync(userId, cartItemId);
            if (item != null)
            {
                _unitOfWork.CartItems.Remove(item);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var items = await _unitOfWork.CartItems.GetUserCartAsync(userId);
            foreach (var item in items)
            {
                _unitOfWork.CartItems.Remove(item);
            }
            await _unitOfWork.SaveChangesAsync();
        }
    }
}

//using FurnitureStore.Models;
//using FurnitureStore.Repositories.Interfaces;
//using FurnitureStore.Services.Interfaces;

//namespace FurnitureStore.Services
//{
//    public class CartService : ICartService
//    {
//        private readonly IUnitOfWork _unitOfWork;

//        public CartService(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

//        public async Task AddToCartAsync(string userId, int productId, int quantity)
//        {
//            var existing = await _unitOfWork.CartItems.GetByUserAndProductAsync(userId, productId);
//            var product = await _unitOfWork.Products.GetByIdAsync(productId);

//            if (product == null)
//                throw new Exception("Product not found.");

//            if (quantity < 1) quantity = 1;
//            if (quantity > product.StockQuantity) quantity = product.StockQuantity;

//            if (existing == null)
//            {
//                await _unitOfWork.CartItems.AddAsync(new CartItem
//                {
//                    UserId = userId,
//                    ProductId = productId,
//                    Quantity = quantity
//                });
//            }
//            else
//            {
//                existing.Quantity += quantity;
//                if (existing.Quantity > product.StockQuantity)
//                    existing.Quantity = product.StockQuantity;

//                _unitOfWork.CartItems.Update(existing);
//            }

//            await _unitOfWork.SaveChangesAsync();
//        }

//        public async Task<IEnumerable<CartItem>> GetUserCartAsync(string userId)
//            => await _unitOfWork.CartItems.GetUserCartAsync(userId);

//        public async Task UpdateQuantityAsync(string userId, int cartItemId, int quantity)
//        {
//            var item = await _unitOfWork.CartItems.GetUserCartItemAsync(userId, cartItemId);
//            if (item == null) return;

//            if (quantity < 1) quantity = 1;
//            if (quantity > item.Product.StockQuantity) quantity = item.Product.StockQuantity;

//            item.Quantity = quantity;
//            _unitOfWork.CartItems.Update(item);
//            await _unitOfWork.SaveChangesAsync();
//        }

//        public async Task RemoveItemAsync(string userId, int cartItemId)
//        {
//            var item = await _unitOfWork.CartItems.GetUserCartItemAsync(userId, cartItemId);
//            if (item == null) return;

//            _unitOfWork.CartItems.Remove(item);
//            await _unitOfWork.SaveChangesAsync();
//        }

//        public async Task ClearCartAsync(string userId)
//        {
//            var items = await _unitOfWork.CartItems.GetUserCartAsync(userId);
//            foreach (var item in items)
//            {
//                _unitOfWork.CartItems.Remove(item);
//            }
//            await _unitOfWork.SaveChangesAsync();
//        }
//    }
//}
