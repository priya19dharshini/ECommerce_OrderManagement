
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace ECommerce.Tests
{
    public class AuthorizationTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        private const string SecretKey =
            "TestSecretKeyForECommerceIntegrationTests123456789";

        public AuthorizationTests(
            CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        private string GenerateToken(string role)
        {
            var claims = new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    "1"),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    "test@example.com"),

                new Claim(
                    ClaimTypes.Name,
                    "Test User"),

                new Claim(
                    ClaimTypes.Role,
                    role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "ECommerceApi",
                audience: "ECommerceClient",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        private void SetAuthorizationToken(string role)
        {
            var token = GenerateToken(role);

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task Admin_ShouldNotReceiveForbidden_WhenCreatingProduct()
        {
            // Arrange
            SetAuthorizationToken("Admin");

            // Act
            var response = await _client.PostAsync(
                "/api/products",
                null);

            // Assert
            Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Customer_ShouldReceiveForbidden_WhenCreatingProduct()
        {
            // Arrange
            SetAuthorizationToken("Customer");

            // Act
            var response = await _client.PostAsync(
                "/api/products",
                null);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Anonymous_ShouldReceiveUnauthorized_WhenCreatingProduct()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await _client.PostAsync(
                "/api/products",
                null);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Admin_ShouldNotReceiveForbidden_WhenCreatingCategory()
        {
            // Arrange
            SetAuthorizationToken("Admin");

            // Act
            var response = await _client.PostAsync(
                "/api/categories",
                null);

            // Assert
            Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Customer_ShouldReceiveForbidden_WhenCreatingCategory()
        {
            // Arrange
            SetAuthorizationToken("Customer");

            // Act
            var response = await _client.PostAsync(
                "/api/categories",
                null);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Anonymous_ShouldReceiveUnauthorized_WhenCreatingCategory()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await _client.PostAsync(
                "/api/categories",
                null);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
