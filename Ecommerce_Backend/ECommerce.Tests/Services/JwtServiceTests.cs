
using ECommerce.Api.Entities;
using ECommerce.Api.Services;
using ECommerce.Api.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace ECommerce.Tests.Services
{
    public class JwtServiceTests
    {
        private readonly JwtSettings _settings;
        private readonly JwtService _jwtService;

        public JwtServiceTests()
        {
            _settings = new JwtSettings
            {
                SecretKey = "ThisIsATestSecretKeyWithMoreThan32Characters!",
                Issuer = "ECommerceApi",
                Audience = "ECommerceClient",
                ExpiryMinutes = 60
            };

            _jwtService = new JwtService(
                Options.Create(_settings));
        }

        private User CreateUser()
        {
            return new User
            {
                UserId = 1,
                Name = "Test Admin",
                Email = "admin@example.com",
                Role = "Admin",
                IsActive = true
            };
        }

        [Fact]
        public void GenerateToken_ShouldReturnNonEmptyToken()
        {
            // Arrange
            var user = CreateUser();

            // Act
            var token = _jwtService.GenerateToken(user);

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(token));
        }

        [Fact]
        public void GenerateToken_ShouldContainCorrectUserClaims()
        {
            // Arrange
            var user = CreateUser();

            // Act
            var token = _jwtService.GenerateToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Assert
            Assert.Equal("ECommerceApi", jwtToken.Issuer);
            Assert.Contains("ECommerceClient", jwtToken.Audiences);

            // Verify Subject (User ID)
            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == JwtRegisteredClaimNames.Sub
                     && c.Value == "1");

            // Verify NameIdentifier (Required by CartController)
            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == ClaimTypes.NameIdentifier
                     && c.Value == "1");

            // Verify Email
            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == JwtRegisteredClaimNames.Email
                     && c.Value == "admin@example.com");

            // Verify Name
            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == ClaimTypes.Name
                     && c.Value == "Test Admin");

            // Verify Role
            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == ClaimTypes.Role
                     && c.Value == "Admin");
        }

        [Fact]
        public void GenerateToken_ShouldCreateValidSignedToken()
        {
            // Arrange
            var user = CreateUser();

            var token = _jwtService.GenerateToken(user);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _settings.Issuer,

                ValidateAudience = true,
                ValidAudience = _settings.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_settings.SecretKey)),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var handler = new JwtSecurityTokenHandler();

            // Act
            var principal = handler.ValidateToken(
                token,
                validationParameters,
                out var validatedToken);

            // Assert
            Assert.NotNull(principal);
            Assert.IsType<JwtSecurityToken>(validatedToken);

            Assert.Equal(
                "1",
                principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            Assert.Equal(
                "Admin",
                principal.FindFirst(ClaimTypes.Role)?.Value);

            Assert.Equal(
                "Test Admin",
                principal.FindFirst(ClaimTypes.Name)?.Value);
        }
    }
}
