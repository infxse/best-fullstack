namespace api.Services;

using Microsoft.AspNetCore.Identity;

public static class AdminSeed
{
    public const string Role = "Admin";

    // Creates the first admin from Admin:Email and Admin:Password. There is no default password.
    public static async Task RunAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var (email, password) = (config["Admin:Email"], config["Admin:Password"]);
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) return;

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync(Role)) await roles.CreateAsync(new IdentityRole(Role));

        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        if (await users.FindByEmailAsync(email) is { } existing)
        {
            // Never promote an existing account: anyone could have registered the address first.
            if (!await users.IsInRoleAsync(existing, Role))
                logger.LogWarning("{Email} already exists and is not an admin. Use another Admin:Email.", email);
            return;
        }

        var user = new IdentityUser { UserName = email, Email = email };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Admin account: " + string.Join(" ", result.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(user, Role);
    }
}
