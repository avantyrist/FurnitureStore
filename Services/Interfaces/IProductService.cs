using FurnitureStore.Models;
using FurnitureStore.ViewModels;

namespace FurnitureStore.Services.Interfaces
{
    public interface IProductService
    {
        Task<(IEnumerable<Product> Items, int TotalCount)> GetCatalogAsync(CatalogFilterViewModel filter);
        Task<Product?> GetDetailsAsync(int id);
        Task<IEnumerable<string>> SearchSuggestionsAsync(string term);
    }
}
