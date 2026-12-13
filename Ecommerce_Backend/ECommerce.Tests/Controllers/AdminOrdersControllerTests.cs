
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using ECommerce.Api.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace ECommerce.Tests.Controllers;

public class AdminOrdersControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly IConfiguration _configuration;

    public AdminOrdersControllerTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();

        _configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();
    }

    private string GenerateToken(string role)
    {
        var settings = _configuration
            .GetSection("JwtSettings")
            .Get<JwtSettings>()!;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(settings.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private void SetAuthorization(string role)
    {
        var token = GenerateToken(role);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    // TEST 1: Admin can retrieve all orders
    [Fact]
    public async Task GetAllOrders_Admin_ShouldReturnSuccess()
    {
        SetAuthorization("Admin");

        var response = await _client.GetAsync(
            "/api/admin/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // TEST 2: Customer cannot retrieve all admin orders
    [Fact]
    public async Task GetAllOrders_Customer_ShouldReturnForbidden()
    {
        SetAuthorization("Customer");

        var response = await _client.GetAsync(
            "/api/admin/orders");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // TEST 3: Unauthenticated user cannot retrieve orders
    [Fact]
    public async Task GetAllOrders_Unauthenticated_ShouldReturnUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.GetAsync(
            "/api/admin/orders");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // TEST 4: Admin can request order details
    [Fact]
    public async Task GetOrderDetails_Admin_ShouldReturnSuccess()
    {
        SetAuthorization("Admin");

        var response = await _client.GetAsync(
            "/api/admin/orders/101");

        // The test database may not contain order 101.
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.NotFound);
    }

    // TEST 5: Customer cannot request admin order details
    [Fact]
    public async Task GetOrderDetails_Customer_ShouldReturnForbidden()
    {
        SetAuthorization("Customer");

        var response = await _client.GetAsync(
            "/api/admin/orders/101");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // TEST 6: Admin can request an order status update
    [Fact]
    public async Task UpdateOrderStatus_Admin_ShouldNotReturnUnauthorizedOrForbidden()
    {
        SetAuthorization("Admin");

        var request = new
        {
            OrderStatus = "Processing"
        };

        var response = await _client.PutAsJsonAsync(
            "/api/admin/orders/101/status",
            request);

        // 200: updated
        // 400: invalid transition
        // 404: order not found
        Assert.DoesNotContain(
            response.StatusCode,
            new[]
            {
                HttpStatusCode.Unauthorized,
                HttpStatusCode.Forbidden
            });
    }

    // TEST 7: Customer cannot update order status
    [Fact]
    public async Task UpdateOrderStatus_Customer_ShouldReturnForbidden()
    {
        SetAuthorization("Customer");

        var request = new
        {
            OrderStatus = "Processing"
        };

        var response = await _client.PutAsJsonAsync(
            "/api/admin/orders/101/status",
            request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
