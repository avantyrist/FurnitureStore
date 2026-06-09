using FurnitureStore.Data;
using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Product?> GetDetailsAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public IQueryable<Product> Query()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Reviews)
                .AsQueryable();
        }

        public async Task<IEnumerable<string>> SearchSuggestionsAsync(string term)
        {
            return await _context.Products
                .Where(p => p.Name.Contains(term) || p.Description.Contains(term))
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .Distinct()
                .Take(10)
                .ToListAsync();
        }
    }
}
