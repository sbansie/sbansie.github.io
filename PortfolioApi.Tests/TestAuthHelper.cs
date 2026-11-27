using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Models;
using System.Net;
using System.Net.Http.Json;

namespace PortfolioApi.Tests;

public static class TestAuthHelper
{
    public static async Task CreateUserWithRoleAsync(
        PortfolioApiFactory factory,
        string email,
        string password,
        string role)
    {
        using var scope =
            factory.Services.CreateScope();

        var roleManager =
            scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            scope.ServiceProvider
                .GetRequiredService<UserManager<User>>();

        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role)
            );
        }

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
                throw new Exception(
                    string.Join(
                        ", ",
                        result.Errors.Select(
                            error => error.Description
                        )
                    )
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

    public static async Task LoginAsync(
        HttpClient client,
        string email,
        string password)
    {
        var response =
            await client.PostAsJsonAsync(
                "/api/Auth/login",
                new
                {
                    email,
                    password
                }
            );

        if (response.StatusCode != HttpStatusCode.OK)
        {
            throw new Exception(
                $"Login mislukt: {response.StatusCode}"
            );
        }
    }
}