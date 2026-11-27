using Microsoft.AspNetCore.Mvc.Testing;
using PortfolioApi.DTOs;
using System.Net;
using System.Net.Http.Json;

namespace PortfolioApi.Tests;

public class BlogpostsIntegrationTests
{
    private static async Task<HttpClient> MaakEditorClient(
        PortfolioApiFactory factory)
    {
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

        return client;
    }

    [Fact]
    public async Task GetBlogposts_Geeft200()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            factory.CreateClient();

        // Act
        var response =
            await client.GetAsync(
                "/api/Blogposts"
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Fact]
    public async Task GetBlogpost_BestaandId_GeeftBlogpost()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var editorClient =
            await MaakEditorClient(factory);

        var createResponse =
            await editorClient.PostAsJsonAsync(
                "/api/Blogposts",
                new
                {
                    titel = "Test blog",
                    inhoud = "Test inhoud",
                    publicatiedatum = DateTime.UtcNow
                }
            );

        var created =
            await createResponse.Content
                .ReadFromJsonAsync<BlogpostDto>();

        var publicClient =
            factory.CreateClient();

        // Act
        var response =
            await publicClient.GetAsync(
                $"/api/Blogposts/{created!.Id}"
            );

        var blogpost =
            await response.Content
                .ReadFromJsonAsync<BlogpostDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        Assert.NotNull(blogpost);

        Assert.Equal(
            "Test blog",
            blogpost!.Titel
        );
    }

    [Fact]
    public async Task PostBlogpost_AlsEditor_MaaktBlogpost()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Blogposts",
                new
                {
                    titel = "Nieuwe blog",
                    inhoud = "Nieuwe inhoud",
                    publicatiedatum = DateTime.UtcNow
                }
            );

        var blogpost =
            await response.Content
                .ReadFromJsonAsync<BlogpostDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );

        Assert.NotNull(blogpost);

        Assert.Equal(
            "Nieuwe blog",
            blogpost!.Titel
        );

        Assert.True(blogpost.Id > 0);
    }

    [Fact]
    public async Task PutBlogpost_WijzigtBlogpost()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        var createResponse =
            await client.PostAsJsonAsync(
                "/api/Blogposts",
                new
                {
                    titel = "Oude blog",
                    inhoud = "Oude inhoud",
                    publicatiedatum = DateTime.UtcNow
                }
            );

        var created =
            await createResponse.Content
                .ReadFromJsonAsync<BlogpostDto>();

        // Act
        var updateResponse =
            await client.PutAsJsonAsync(
                $"/api/Blogposts/{created!.Id}",
                new
                {
                    titel = "Nieuwe blogtitel",
                    inhoud = "Nieuwe inhoud",
                    publicatiedatum = DateTime.UtcNow
                }
            );

        var getResponse =
            await client.GetAsync(
                $"/api/Blogposts/{created.Id}"
            );

        var updated =
            await getResponse.Content
                .ReadFromJsonAsync<BlogpostDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            updateResponse.StatusCode
        );

        Assert.Equal(
            "Nieuwe blogtitel",
            updated!.Titel
        );
    }

    [Fact]
    public async Task DeleteBlogpost_VerwijdertBlogpost()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        var createResponse =
            await client.PostAsJsonAsync(
                "/api/Blogposts",
                new
                {
                    titel = "Te verwijderen blog",
                    inhoud = "Test",
                    publicatiedatum = DateTime.UtcNow
                }
            );

        var created =
            await createResponse.Content
                .ReadFromJsonAsync<BlogpostDto>();

        // Act
        var deleteResponse =
            await client.DeleteAsync(
                $"/api/Blogposts/{created!.Id}"
            );

        var getResponse =
            await client.GetAsync(
                $"/api/Blogposts/{created.Id}"
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode
        );

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode
        );
    }
}