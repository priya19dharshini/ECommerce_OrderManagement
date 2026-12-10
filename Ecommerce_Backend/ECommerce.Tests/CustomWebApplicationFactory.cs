
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ECommerce.Tests
{
    public class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        private const string TestSecretKey =
            "TestSecretKeyForECommerceIntegrationTests123456789";

        private readonly string _databaseName =
            $"ECommerceAuthorizationTestDB_{Guid.NewGuid()}";

        public CustomWebApplicationFactory()
        {
            Environment.SetEnvironmentVariable(
                "JwtSettings__SecretKey",
                TestSecretKey);

            Environment.SetEnvironmentVariable(
                "JwtSettings__Issuer",
                "ECommerceApi");

            Environment.SetEnvironmentVariable(
                "JwtSettings__Audience",
                "ECommerceClient");

            Environment.SetEnvironmentVariable(
                "JwtSettings__ExpiryMinutes",
                "60");
        }

        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Remove existing database registrations
                services.RemoveAll<AppDbContext>();

                services.RemoveAll<DbContextOptions<AppDbContext>>();

                // Register isolated InMemory database
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_databaseName);
                });
            });
        }
    }
}
