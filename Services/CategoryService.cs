using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using FurnitureStore.Services.Interfaces;

namespace FurnitureStore.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await _unitOfWork.Categories.GetAllWithChildrenAsync();
    }
}
