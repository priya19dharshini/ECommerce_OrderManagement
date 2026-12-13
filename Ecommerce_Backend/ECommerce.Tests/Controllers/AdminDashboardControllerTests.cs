
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerce.Api.Settings;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace ECommerce.Tests.Controllers;

public class AdminDashboardControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly IConfiguration _configuration;

    public AdminDashboardControllerTests(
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

    [Fact]
    public async Task GetDashboardSummary_Admin_ShouldReturnSuccess()
    {
        var token = GenerateToken("Admin");

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        var response = await _client.GetAsync(
            "/api/admin/dashboard/summary");

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task GetDashboardSummary_Customer_ShouldReturnForbidden()
    {
        var token = GenerateToken("Customer");

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        var response = await _client.GetAsync(
            "/api/admin/dashboard/summary");

        Assert.Equal(
            System.Net.HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task GetDashboardSummary_Unauthenticated_ShouldReturnUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.GetAsync(
            "/api/admin/dashboard/summary");

        Assert.Equal(
            System.Net.HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetSalesStatistics_Admin_ShouldReturnSuccess()
    {
        var token = GenerateToken("Admin");

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        var response = await _client.GetAsync(
            "/api/admin/dashboard/sales-statistics");

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task GetSalesStatistics_Customer_ShouldReturnForbidden()
    {
        var token = GenerateToken("Customer");

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        var response = await _client.GetAsync(
            "/api/admin/dashboard/sales-statistics");

        Assert.Equal(
            System.Net.HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task GetSalesStatistics_Unauthenticated_ShouldReturnUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.GetAsync(
            "/api/admin/dashboard/sales-statistics");

        Assert.Equal(
            System.Net.HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
}
