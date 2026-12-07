
using ECommerce.Api.Models;

namespace ECommerce.Api.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<Category?> GetByIdAsync(int id);
    }
}
