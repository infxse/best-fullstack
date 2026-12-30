using System.Net;
using api.Data;
using api.Dtos;
using api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace api.Tests;

public sealed class AuthTests : IDisposable
{
    private const string Password = "a long test password";
    private readonly ShopFactory _shop = new();
    private readonly HttpClient _client;

    public AuthTests() => _client = _shop.CreateClient();
    public void Dispose() => _shop.Dispose();

    private Task<HttpResponseMessage> Post(string action, string password = Password, string email = "kim@shop.test") =>
        _client.PostAsJsonAsync($"/api/auth/{action}", new { email, password });

    [Theory]
    [InlineData("POST", "/api/products")]
    [InlineData("PUT", "/api/products/sample-product-one")]
    [InlineData("DELETE", "/api/products/sample-product-one")]
    [InlineData("POST", "/api/categories")]
    [InlineData("DELETE", "/api/categories/category-a")]
    [InlineData("GET", "/api/images/products")]
    [InlineData("DELETE", "/api/images/products/1")]
    public async Task Management_endpoints_need_an_admin(string method, string url)
    {
        Task<HttpResponseMessage> Send() => _client.SendAsync(
            new HttpRequestMessage(new HttpMethod(method), url) { Content = JsonContent.Create(new { }) });

        Assert.Equal(HttpStatusCode.Unauthorized, (await Send()).StatusCode);
        (await Post("register")).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden, (await Send()).StatusCode);
    }

    [Fact]
    public async Task Registers_logs_out_and_logs_in()
    {
        (await Post("register")).EnsureSuccessStatusCode();
        var me = await _client.GetFromJsonAsync<UserDto>("/api/auth/me");
        Assert.Equal(("kim@shop.test", false), (me!.Email, me.IsAdmin));

        await _client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/auth/me")).StatusCode);
        (await Post("login")).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Login_is_rate_limited_per_client()
    {
        for (var i = 0; i < 10; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await Post("login", email: $"user{i}@shop.test")).StatusCode);

        var limited = await Post("login", email: "other@shop.test");
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(limited.Headers.Contains("Retry-After"));
    }

    private Task<HttpResponseMessage> LoginFrom(string remoteIp, string forwardedFor, string email)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { email, password = Password }),
        };
        request.Headers.Add(ShopFactory.RemoteIpHeader, remoteIp);
        request.Headers.Add("X-Forwarded-For", forwardedFor);
        return _client.SendAsync(request);
    }

    [Fact]
    public async Task Clients_behind_a_trusted_proxy_have_their_own_login_limit()
    {
        for (var i = 0; i < 10; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginFrom("127.0.0.1", "198.51.100.1", $"user{i}@shop.test")).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await LoginFrom("127.0.0.1", "198.51.100.1", "x@shop.test")).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await LoginFrom("127.0.0.1", "198.51.100.2", "x@shop.test")).StatusCode);
    }

    [Fact]
    public async Task Forwarded_for_from_an_untrusted_client_does_not_reset_the_login_limit()
    {
        for (var i = 0; i < 10; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginFrom("203.0.113.9", $"198.51.100.{i}", $"user{i}@shop.test")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await LoginFrom("203.0.113.9", "198.51.100.99", "x@shop.test")).StatusCode);
    }

    [Fact]
    public async Task Session_cookie_is_locked_down()
    {
        var cookie = Assert.Single((await Post("register")).Headers.GetValues("Set-Cookie")).ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=strict", cookie);
    }

    [Fact]
    public async Task Stores_an_argon2id_hash()
    {
        await Post("register");
        using var scope = _shop.Services.CreateScope();
        var user = scope.ServiceProvider.GetRequiredService<ShopContext>().Users.Single(u => u.Email == "kim@shop.test");
        Assert.StartsWith("$argon2id$", user.PasswordHash);
        Assert.DoesNotContain(Password, user.PasswordHash);
    }

    [Fact]
    public void Weak_old_hashes_are_flagged_for_an_upgrade()
    {
        var old = new char[Geralt.Argon2id.HashSize];
        Geralt.Argon2id.ComputeHash(old, System.Text.Encoding.UTF8.GetBytes(Password), 2, 19 * 1024 * 1024);
        var stored = new string(old).TrimEnd('\0');

        var result = new Argon2PasswordHasher().VerifyHashedPassword(new IdentityUser(), stored, Password);

        Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, result);
    }

    [Theory]
    [InlineData("not-an-email", Password)]
    [InlineData("kim@shop.test", "too short")]
    public async Task Rejects_bad_registrations(string email, string password) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await Post("register", password, email)).StatusCode);

    [Theory]
    [InlineData("o'brien@shop.test")]
    [InlineData("müller@shop.test")]
    public async Task Accepts_emails_with_special_characters(string email)
    {
        (await Post("register", email: email)).EnsureSuccessStatusCode();
        (await Post("login", email: email)).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Locks_an_account_after_five_wrong_passwords()
    {
        await Post("register");
        await _client.PostAsync("/api/auth/logout", null);
        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await Post("login", "wrong password here")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Post("login")).StatusCode);
    }

    [Fact]
    public async Task Never_promotes_an_existing_account_to_admin()
    {
        await Post("register", email: "taken@shop.test");
        using var scope = _shop.Services.CreateScope();
        var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Admin:Email"] = "taken@shop.test", ["Admin:Password"] = Password })
            .Build();

        await AdminSeed.RunAsync(scope.ServiceProvider, config, Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        Assert.False(await users.IsInRoleAsync((await users.FindByEmailAsync("taken@shop.test"))!, AdminSeed.Role));
    }
}
