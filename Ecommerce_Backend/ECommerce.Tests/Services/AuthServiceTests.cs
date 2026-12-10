
using ECommerce.Api.DTOs.Auth;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using ECommerce.Api.Services.Interfaces;
using Moq;

namespace ECommerce.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IJwtService> _jwtServiceMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _jwtServiceMock = new Mock<IJwtService>();

            _authService = new AuthService(
                _userRepositoryMock.Object,
                _jwtServiceMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_ValidRequest_ReturnsAuthResponse()
        {
            // Arrange
            var request = new RegisterRequestDto
            {
                Name = "Test Customer",
                Email = "customer@example.com",
                Password = "Test@12345"
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync(
                    request.Email.ToLowerInvariant(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            _jwtServiceMock
                .Setup(x => x.GenerateToken(It.IsAny<User>()))
                .Returns("test-jwt-token");

            // Act
            var result = await _authService.RegisterAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Customer", result.Name);
            Assert.Equal("customer@example.com", result.Email);
            Assert.Equal("Customer", result.Role);
            Assert.Equal("test-jwt-token", result.Token);

            _userRepositoryMock.Verify(
                x => x.AddAsync(
                    It.Is<User>(u =>
                        u.Email == "customer@example.com" &&
                        u.Role == "Customer" &&
                        BCrypt.Net.BCrypt.Verify(
                            request.Password, u.PasswordHash)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _userRepositoryMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_DuplicateEmail_ThrowsException()
        {
            // Arrange
            var request = new RegisterRequestDto
            {
                Name = "Test Customer",
                Email = "customer@example.com",
                Password = "Test@12345"
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync(
                    request.Email.ToLowerInvariant(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new User
                {
                    UserId = 1,
                    Email = request.Email
                });

            // Act
            var exception = await Assert.ThrowsAsync<
                InvalidOperationException>(
                    () => _authService.RegisterAsync(request));

            // Assert
            Assert.Equal(
                "An account with this email already exists.",
                exception.Message);

            _userRepositoryMock.Verify(
                x => x.AddAsync(
                    It.IsAny<User>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
        {
            // Arrange
            var password = "Test@12345";

            var user = new User
            {
                UserId = 1,
                Name = "Test Customer",
                Email = "customer@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Customer",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync(
                    user.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _jwtServiceMock
                .Setup(x => x.GenerateToken(user))
                .Returns("test-jwt-token");

            var request = new LoginRequestDto
            {
                Email = user.Email,
                Password = password
            };

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            Assert.Equal(user.UserId, result.UserId);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal("Customer", result.Role);
            Assert.Equal("test-jwt-token", result.Token);
        }

        [Fact]
        public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var user = new User
            {
                UserId = 1,
                Email = "customer@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Correct@123"),
                Role = "Customer",
                IsActive = true
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync(
                    user.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            var request = new LoginRequestDto
            {
                Email = user.Email,
                Password = "Wrong@123"
            };

            // Act
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _authService.LoginAsync(request));
        }

        [Fact]
        public async Task LoginAsync_UnknownEmail_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var request = new LoginRequestDto
            {
                Email = "unknown@example.com",
                Password = "Test@12345"
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync(
                    request.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            // Act
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _authService.LoginAsync(request));
        }

        [Fact]
        public async Task LoginAsync_InactiveUser_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var password = "Test@12345";

            var user = new User
            {
                UserId = 1,
                Email = "customer@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Customer",
                IsActive = false
            };

            _userRepositoryMock
                .Setup(x => x.GetByEmailAsync(
                    user.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            var request = new LoginRequestDto
            {
                Email = user.Email,
                Password = password
            };

            // Act
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _authService.LoginAsync(request));
        }
    }
}
