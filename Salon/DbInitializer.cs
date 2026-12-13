using Microsoft.AspNetCore.Identity;
using Salon.Data;

static class DbInitializer
{
    public static async Task Seed(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        if (!await roles.RoleExistsAsync("admin")) Check(await roles.CreateAsync(new("admin")));
        const string file = "demo-password.txt";
        var initialize = !File.Exists(file);
        if (initialize) await File.WriteAllTextAsync(file, Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)));
        var password = await File.ReadAllTextAsync(file);
        foreach (var email in new[] { "admin@example.test", "user@example.test" })
        {
            if (await users.FindByNameAsync(email) is { } existing)
            {
                if (initialize)
                    Check(await users.ResetPasswordAsync(existing, await users.GeneratePasswordResetTokenAsync(existing), password));
                continue;
            }
            var user = new ApplicationUser { UserName = email, Email = email };
            Check(await users.CreateAsync(user, password));
            if (email.StartsWith("admin")) Check(await users.AddToRoleAsync(user, "admin"));
        }
    }

    static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}

