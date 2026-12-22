using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace api.Tests;

// Each instance gets its own database and image folder, so tests never touch the real shop.
public class ShopFactory : WebApplicationFactory<Program>
{
    public string Root { get; } = Directory.CreateTempSubdirectory("shop-").FullName;
    public string ImagesDir => Path.Combine(Root, "images", "products");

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
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (disposing && Directory.Exists(Root)) Directory.Delete(Root, recursive: true);
    }
}
