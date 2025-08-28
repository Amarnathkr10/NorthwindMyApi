using NorthwindMyApi.Application.Repositories;
using NorthwindMyApi.Application.Models;
using NorthwindMyApi.Application.Services;


namespace NorthwindMyApi.Infra.ServicesImpl
{
    public class CategoryService: ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
