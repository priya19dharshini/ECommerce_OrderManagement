
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Xunit;

namespace ECommerce.Tests.Services
{
    public class JwtValidationTests
    {
        private const string SecretKey =
            "ThisIsATestSecretKeyWithMoreThan32Characters!";

        private const string Issuer = "ECommerceApi";
        private const string Audience = "ECommerceClient";

        private TokenValidationParameters GetValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = Issuer,

                ValidateAudience = true,
                ValidAudience = Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(SecretKey)),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        }

        private string GenerateToken(
            DateTime expires,
            string issuer = Issuer,
            string audience = Audience,
            string signingKey = SecretKey)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(signingKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                expires: expires,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [Fact]
        public void ValidateToken_WithInvalidToken_ShouldThrowException()
        {
            // Arrange
            var handler = new JwtSecurityTokenHandler();
            var invalidToken = "this-is-not-a-valid-jwt";

            // Act & Assert
            Assert.ThrowsAny<Exception>(() =>
                handler.ValidateToken(
                    invalidToken,
                    GetValidationParameters(),
                    out _));
        }

        [Fact]
        public void ValidateToken_WithExpiredToken_ShouldThrowException()
        {
            // Arrange
            var expiredToken = GenerateToken(
                DateTime.UtcNow.AddMinutes(-10));

            var handler = new JwtSecurityTokenHandler();

            // Act & Assert
            Assert.Throws<SecurityTokenExpiredException>(() =>
                handler.ValidateToken(
                    expiredToken,
                    GetValidationParameters(),
                    out _));
        }

        [Fact]
        public void ValidateToken_WithWrongIssuer_ShouldThrowException()
        {
            // Arrange
            var token = GenerateToken(
                DateTime.UtcNow.AddMinutes(30),
                issuer: "WrongIssuer");

            var handler = new JwtSecurityTokenHandler();

            // Act & Assert
            Assert.Throws<SecurityTokenInvalidIssuerException>(() =>
                handler.ValidateToken(
                    token,
                    GetValidationParameters(),
                    out _));
        }

        [Fact]
        public void ValidateToken_WithWrongAudience_ShouldThrowException()
        {
            // Arrange
            var token = GenerateToken(
                DateTime.UtcNow.AddMinutes(30),
                audience: "WrongAudience");

            var handler = new JwtSecurityTokenHandler();

            // Act & Assert
            Assert.Throws<SecurityTokenInvalidAudienceException>(() =>
                handler.ValidateToken(
                    token,
                    GetValidationParameters(),
                    out _));
        }
    }
}
