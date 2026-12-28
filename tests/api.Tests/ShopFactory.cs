using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace api.Tests;

// Each instance gets its own database and image folder, so tests never touch the real shop.
public class ShopFactory : WebApplicationFactory<Program>
{
    public string Root { get; } = Directory.CreateTempSubdirectory("shop-").FullName;
    public string ImagesDir => Path.Combine(Root, "images", "products");

    // TestServer sets no remote address; tests pick one with this header, loopback (a trusted proxy) by default.
    public const string RemoteIpHeader = "X-Test-Remote-Ip";

    public const string AdminEmail = "admin@shop.test";
    public const string AdminPassword = "test-only-admin-password";

    // The cookie handler of this client keeps the session after the login.
    public async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = CreateClient();
        (await client.PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, password = AdminPassword }))
            .EnsureSuccessStatusCode();
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Shop", $"Data Source={Path.Combine(Root, "shop.db")}");
        builder.UseSetting("Images:Directory", ImagesDir);
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Password", AdminPassword);
        builder.ConfigureServices(services => services.AddTransient<IStartupFilter, RemoteIpStartupFilter>());
    }

    private sealed class RemoteIpStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, nextMiddleware) =>
            {
                context.Connection.RemoteIpAddress = context.Request.Headers.TryGetValue(RemoteIpHeader, out var ip)
                    ? IPAddress.Parse(ip.ToString())
                    : IPAddress.Loopback;
                return nextMiddleware(context);
            });
            next(app);
        };
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (disposing && Directory.Exists(Root)) Directory.Delete(Root, recursive: true);
    }
}
