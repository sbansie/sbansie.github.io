using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Models;
using System.Net;
using System.Net.Http.Json;

namespace PortfolioApi.Tests;

public class AuthIntegrationTests
{
    [Fact]
    public async Task Register_NieuweGebruiker_KrijgtGastRol()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            }
        );

        var email =
            $"gast-{Guid.NewGuid()}@test.nl";

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Auth/register",
                new
                {
                    email,
                    password = "Test123!"
                }
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        using var scope =
            factory.Services.CreateScope();

        var userManager =
            scope.ServiceProvider
                .GetRequiredService<UserManager<User>>();

        var user =
            await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        Assert.True(
            await userManager.IsInRoleAsync(
                user!,
                "Gast"
            )
        );
    }

    [Fact]
    public async Task Login_GeldigeGebruiker_GeeftCookie()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            }
        );

        var email =
            $"login-{Guid.NewGuid()}@test.nl";

        await client.PostAsJsonAsync(
            "/api/Auth/register",
            new
            {
                email,
                password = "Test123!"
            }
        );

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Auth/login",
                new
                {
                    email,
                    password = "Test123!"
                }
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        Assert.True(
            response.Headers.TryGetValues(
                "Set-Cookie",
                out var cookies
            )
        );

        Assert.NotEmpty(cookies!);
    }

    [Fact]
    public async Task PostProject_ZonderLogin_Geeft401()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            }
        );

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Geen toegang",
                    beschrijving = "Test",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    [Fact]
    public async Task PostProject_AlsGast_Geeft403()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            }
        );

        var email =
            $"gast-{Guid.NewGuid()}@test.nl";

        await client.PostAsJsonAsync(
            "/api/Auth/register",
            new
            {
                email,
                password = "Test123!"
            }
        );

        await TestAuthHelper.LoginAsync(
            client,
            email,
            "Test123!"
        );

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Gast project",
                    beschrijving = "Mag niet",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    [Fact]
    public async Task PostProject_AlsEditor_Geeft201()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            }
        );

        var email =
            $"editor-{Guid.NewGuid()}@test.nl";

        await TestAuthHelper.CreateUserWithRoleAsync(
            factory,
            email,
            "Editor123!",
            "Editor"
        );

        await TestAuthHelper.LoginAsync(
            client,
            email,
            "Editor123!"
        );

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Editor project",
                    beschrijving = "Test",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );
    }

    [Fact]
    public async Task PostProject_AlsAdmin_Geeft201()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            }
        );

        var email =
            $"admin-{Guid.NewGuid()}@test.nl";

        await TestAuthHelper.CreateUserWithRoleAsync(
            factory,
            email,
            "Admin123!",
            "Admin"
        );

        await TestAuthHelper.LoginAsync(
            client,
            email,
            "Admin123!"
        );

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Admin project",
                    beschrijving = "Test",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );
    }
}