using FurnitureStore.Models;

namespace FurnitureStore.Repositories.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        IQueryable<Product> Query();
        Task<Product?> GetDetailsAsync(int id);
        Task<IEnumerable<string>> SearchSuggestionsAsync(string term);
    }
}
