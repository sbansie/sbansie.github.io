using Microsoft.AspNetCore.Mvc.Testing;
using PortfolioApi.DTOs;
using System.Net;
using System.Net.Http.Json;

namespace PortfolioApi.Tests;

public class ProjectsIntegrationTests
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
    public async Task GetProjects_Geeft200()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client = factory.CreateClient();

        // Act
        var response =
            await client.GetAsync("/api/Projects");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Fact]
    public async Task GetProject_BestaandId_GeeftProject()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var editorClient =
            await MaakEditorClient(factory);

        var createResponse =
            await editorClient.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Test project",
                    beschrijving = "Beschrijving",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        var created =
            await createResponse.Content
                .ReadFromJsonAsync<ProjectDto>();

        var publicClient =
            factory.CreateClient();

        // Act
        var response =
            await publicClient.GetAsync(
                $"/api/Projects/{created!.Id}"
            );

        var project =
            await response.Content
                .ReadFromJsonAsync<ProjectDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        Assert.NotNull(project);

        Assert.Equal(
            "Test project",
            project!.Titel
        );
    }

    [Fact]
    public async Task PostProject_AlsEditor_MaaktProject()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        // Act
        var response =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Nieuw project",
                    beschrijving = "Beschrijving",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        var project =
            await response.Content
                .ReadFromJsonAsync<ProjectDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );

        Assert.NotNull(project);

        Assert.Equal(
            "Nieuw project",
            project!.Titel
        );

        Assert.True(project.Id > 0);
    }

    [Fact]
    public async Task PutProject_WijzigtProject()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        var createResponse =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Oude titel",
                    beschrijving = "Beschrijving",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        var created =
            await createResponse.Content
                .ReadFromJsonAsync<ProjectDto>();

        // Act
        var updateResponse =
            await client.PutAsJsonAsync(
                $"/api/Projects/{created!.Id}",
                new
                {
                    titel = "Nieuwe titel",
                    beschrijving = "Nieuwe beschrijving",
                    categorie = "Web",
                    gitHubUrl = "https://github.com/nieuw",
                    datum = DateTime.UtcNow
                }
            );

        var getResponse =
            await client.GetAsync(
                $"/api/Projects/{created.Id}"
            );

        var updated =
            await getResponse.Content
                .ReadFromJsonAsync<ProjectDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            updateResponse.StatusCode
        );

        Assert.Equal(
            "Nieuwe titel",
            updated!.Titel
        );
    }

    [Fact]
    public async Task DeleteProject_VerwijdertProject()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        var createResponse =
            await client.PostAsJsonAsync(
                "/api/Projects",
                new
                {
                    titel = "Te verwijderen",
                    beschrijving = "Beschrijving",
                    categorie = "Software",
                    gitHubUrl = "https://github.com/test",
                    datum = DateTime.UtcNow
                }
            );

        var created =
            await createResponse.Content
                .ReadFromJsonAsync<ProjectDto>();

        // Act
        var deleteResponse =
            await client.DeleteAsync(
                $"/api/Projects/{created!.Id}"
            );

        var getResponse =
            await client.GetAsync(
                $"/api/Projects/{created.Id}"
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

    [Fact]
    public async Task GetProject_OnbekendId_Geeft404()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            factory.CreateClient();

        // Act
        var response =
            await client.GetAsync(
                "/api/Projects/9999"
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }

    [Fact]
    public async Task PostProject_OngeldigeInvoer_Geeft400()
    {
        // Arrange
        using var factory =
            new PortfolioApiFactory();

        var client =
            await MaakEditorClient(factory);

        var invalidJson = """
        {
            "titel": "",
            "beschrijving": "",
            "categorie": "",
            "gitHubUrl": "geen-geldige-url",
            "datum": "verkeerde waarde"
        }
        """;

        var content =
            new StringContent(
                invalidJson,
                System.Text.Encoding.UTF8,
                "application/json"
            );

        // Act
        var response =
            await client.PostAsync(
                "/api/Projects",
                content
            );

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }
}