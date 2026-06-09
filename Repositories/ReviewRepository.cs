using FurnitureStore.Data;
using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Repositories
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(ApplicationDbContext context) : base(context) { }

        /// <summary>
        /// Оптимизированная проверка факта покупки товара пользователем.
        /// Генерирует быстрый SQL-запрос IF EXISTS (SELECT 1 FROM ...) без выгрузки сущностей.
        /// </summary>
        public async Task<bool> HasUserPurchasedProductAsync(string userId, int productId)
        {
            return await _context.OrderItems
                .AnyAsync(oi => oi.ProductId == productId
                             && oi.Order.UserId == userId);
        }

        /// <summary>
        /// Оптимизированная проверка наличия существующего отзыва от пользователя на этот товар.
        /// </summary>
        public async Task<bool> HasUserReviewedAsync(string userId, int productId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.UserId == userId
                            && r.ProductId == productId);
        }
    }
}

//using FurnitureStore.Data;
//using FurnitureStore.Models;
//using FurnitureStore.Repositories.Interfaces;
//using Microsoft.EntityFrameworkCore;

//namespace FurnitureStore.Repositories
//{
//    public class ReviewRepository : Repository<Review>, IReviewRepository
//    {
//        public ReviewRepository(ApplicationDbContext context) : base(context) { }

//        public async Task<bool> HasUserPurchasedProductAsync(string userId, int productId)
//        {
//            return await _context.OrderItems
//                .Include(oi => oi.Order)
//                .AnyAsync(oi => oi.ProductId == productId && oi.Order.UserId == userId);
//        }

//        public async Task<bool> HasUserReviewedAsync(string userId, int productId)
//        {
//            return await _context.Reviews.AnyAsync(r => r.UserId == userId && r.ProductId == productId);
//        }
//    }
//}
