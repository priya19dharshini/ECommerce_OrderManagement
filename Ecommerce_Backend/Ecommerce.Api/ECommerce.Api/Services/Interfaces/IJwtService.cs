using ECommerce.Api.Entities;

namespace ECommerce.Api.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}