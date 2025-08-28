using System;

using NorthwindMyApi.Application.Models;

namespace NorthwindMyApi.Application.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();

    }
}
