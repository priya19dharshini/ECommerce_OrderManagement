
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(int id);
    }
}
