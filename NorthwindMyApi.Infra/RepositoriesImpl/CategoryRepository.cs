using Microsoft.EntityFrameworkCore;
using NorthwindMyApi.Application.Data;
using NorthwindMyApi.Application.Repositories;
using NorthwindMyApi.Application.Models;

namespace NorthwindMyApi.Infra.RepositoriesImpl
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
