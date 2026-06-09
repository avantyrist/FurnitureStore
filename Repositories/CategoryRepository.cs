using FurnitureStore.Data;
using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Category>> GetAllWithChildrenAsync()
        {
            return await _context.Categories
                .Include(c => c.Children)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
