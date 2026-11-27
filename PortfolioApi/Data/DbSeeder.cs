using Microsoft.AspNetCore.Identity;
using PortfolioApi.Models;

namespace PortfolioApi.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAndUsersAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleManager =
            scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            scope.ServiceProvider
                .GetRequiredService<UserManager<User>>();

        var configuration =
            scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

        // Rollen aanmaken
        string[] roles =
        {
            "Gast",
            "Editor",
            "Admin"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role)
                );
            }
        }

        // Gegevens ophalen uit User Secrets
        var editorEmail =
            configuration["SeedUsers:EditorEmail"];

        var editorPassword =
            configuration["SeedUsers:EditorPassword"];

        var adminEmail =
            configuration["SeedUsers:AdminEmail"];

        var adminPassword =
            configuration["SeedUsers:AdminPassword"];

        // Alleen lokale testgebruikers maken
        // als de secrets aanwezig zijn
        if (!string.IsNullOrWhiteSpace(editorEmail) &&
            !string.IsNullOrWhiteSpace(editorPassword))
        {
            await CreateUserWithRoleAsync(
                userManager,
                editorEmail,
                editorPassword,
                "Editor"
            );
        }

        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword))
        {
            await CreateUserWithRoleAsync(
                userManager,
                adminEmail,
                adminPassword,
                "Admin"
            );
        }
    }

    private static async Task CreateUserWithRoleAsync(
        UserManager<User> userManager,
        string email,
        string password,
        string role)
    {
        var user =
            await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result =
                await userManager.CreateAsync(
                    user,
                    password
                );

            if (!result.Succeeded)
            {
                var errors =
                    string.Join(
                        ", ",
                        result.Errors.Select(error =>
                            error.Description)
                    );

                throw new Exception(
                    $"Gebruiker {email} kon niet worden aangemaakt: {errors}"
                );
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(
                user,
                role
            );
        }
    }
}