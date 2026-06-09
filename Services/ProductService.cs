using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using FurnitureStore.Services.Interfaces;
using FurnitureStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(IEnumerable<Product> Items, int TotalCount)> GetCatalogAsync(CatalogFilterViewModel filter)
        {
            // Формируем базовый IQueryable через репозиторий для ленивого построения SQL-запроса
            var query = _unitOfWork.Products.Query();

            // Фильтрация по текстовому поиску (Name или Description)
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                string searchLower = filter.Search.Trim().ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchLower)
                                      || p.Description.ToLower().Contains(searchLower));
            }

            // Фильтрация по категории
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            // Дополнительные свойства для фильтрации (полезно при расширении UI)
            if (!string.IsNullOrWhiteSpace(filter.Material))
                query = query.Where(p => p.Material == filter.Material);

            if (!string.IsNullOrWhiteSpace(filter.Color))
                query = query.Where(p => p.Color == filter.Color);

            if (!string.IsNullOrWhiteSpace(filter.Style))
                query = query.Where(p => p.Style == filter.Style);

            if (filter.MinPrice.HasValue)
                query = query.Where(p => (p.DiscountPrice ?? p.Price) >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => (p.DiscountPrice ?? p.Price) <= filter.MaxPrice.Value);

            // Подсчет общего количества записей до применения пагинации
            int totalCount = await query.CountAsync();

            // Сортировка. Выражение (p.DiscountPrice ?? p.Price) транслируется EF Core в SQL как COALESCE(DiscountPrice, Price)
            query = filter.SortBy switch
            {
                "price_asc" => query.OrderBy(p => p.DiscountPrice ?? p.Price),
                "price_desc" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Name) // Сортировка по умолчанию
            };

            // Постраничный вывод (Pagination)
            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Product?> GetDetailsAsync(int id)
            => await _unitOfWork.Products.GetDetailsAsync(id);

        public async Task<IEnumerable<string>> SearchSuggestionsAsync(string term)
            => await _unitOfWork.Products.SearchSuggestionsAsync(term);
    }
}

//using FurnitureStore.Repositories.Interfaces;
//using FurnitureStore.Services.Interfaces;
//using FurnitureStore.ViewModels;
//using Microsoft.EntityFrameworkCore;

//namespace FurnitureStore.Services
//{
//    public class ProductService : IProductService
//    {
//        private readonly IUnitOfWork _unitOfWork;

//        public ProductService(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<(IEnumerable<Models.Product> Items, int TotalCount)> GetCatalogAsync(CatalogFilterViewModel filter)
//        {
//            var query = _unitOfWork.Products.Query();

//            if (!string.IsNullOrWhiteSpace(filter.Search))
//            {
//                query = query.Where(p => p.Name.Contains(filter.Search) || p.Description.Contains(filter.Search));
//            }

//            if (filter.CategoryId.HasValue)
//            {
//                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
//            }

//            if (filter.MinPrice.HasValue)
//            {
//                query = query.Where(p => (p.DiscountPrice ?? p.Price) >= filter.MinPrice.Value);
//            }

//            if (filter.MaxPrice.HasValue)
//            {
//                query = query.Where(p => (p.DiscountPrice ?? p.Price) <= filter.MaxPrice.Value);
//            }

//            if (!string.IsNullOrWhiteSpace(filter.Material))
//            {
//                query = query.Where(p => p.Material == filter.Material);
//            }

//            if (!string.IsNullOrWhiteSpace(filter.Color))
//            {
//                query = query.Where(p => p.Color == filter.Color);
//            }

//            if (!string.IsNullOrWhiteSpace(filter.Style))
//            {
//                query = query.Where(p => p.Style == filter.Style);
//            }

//            query = filter.SortBy switch
//            {
//                "price_asc" => query.OrderBy(p => p.DiscountPrice ?? p.Price),
//                "price_desc" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
//                "newest" => query.OrderByDescending(p => p.CreatedAt),
//                _ => query.OrderBy(p => p.Name)
//            };

//            var totalCount = await query.CountAsync();

//            var items = await query
//                .Skip((filter.Page - 1) * filter.PageSize)
//                .Take(filter.PageSize)
//                .ToListAsync();

//            return (items, totalCount);
//        }

//        public async Task<Models.Product?> GetDetailsAsync(int id)
//            => await _unitOfWork.Products.GetDetailsAsync(id);

//        public async Task<IEnumerable<string>> SearchSuggestionsAsync(string term)
//            => await _unitOfWork.Products.SearchSuggestionsAsync(term);
//    }
//}
