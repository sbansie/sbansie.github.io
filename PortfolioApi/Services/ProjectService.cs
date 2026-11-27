using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.DTOs;
using PortfolioApi.Models;

namespace PortfolioApi.Services;

public class ProjectService
{
    // DbContext wordt gebruikt om met de database te communiceren.
    private readonly PortfolioDbContext _context;

    // Dependency Injection:
    // PortfolioDbContext wordt automatisch door ASP.NET Core meegegeven.
    public ProjectService(PortfolioDbContext context)
    {
        _context = context;
    }

    // Haalt alle projecten uit de database op.
    // De Project entities worden omgezet naar ProjectDto's.
    public async Task<List<ProjectDto>> GetAllAsync()
    {
        return await _context.Projects
            .Select(project => new ProjectDto
            {
                Id = project.Id,
                Titel = project.Titel,
                Beschrijving = project.Beschrijving,
                Categorie = project.Categorie,
                GitHubUrl = project.GitHubUrl,
                Datum = project.Datum
            })
            .ToListAsync();
    }

    // Zoekt één project op basis van het id.
    // Geeft null terug als het project niet bestaat.
    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return null;

        // Zet de Project entity om naar een ProjectDto.
        return new ProjectDto
        {
            Id = project.Id,
            Titel = project.Titel,
            Beschrijving = project.Beschrijving,
            Categorie = project.Categorie,
            GitHubUrl = project.GitHubUrl,
            Datum = project.Datum
        };
    }

    // Maakt een nieuw project aan.
    // De gegevens komen binnen via ProjectCreateDto.
    public async Task<ProjectDto> CreateAsync(ProjectCreateDto dto)
    {
        // Zet de DTO om naar een Project entity.
        var project = new Project
        {
            Titel = dto.Titel,
            Beschrijving = dto.Beschrijving,
            Categorie = dto.Categorie,
            GitHubUrl = dto.GitHubUrl,
            Datum = dto.Datum
        };

        // Voeg het nieuwe project toe aan EF Core.
        _context.Projects.Add(project);

        // Sla de wijziging daadwerkelijk op in SQL Server.
        await _context.SaveChangesAsync();

        // Geef het aangemaakte project terug als DTO.
        return new ProjectDto
        {
            Id = project.Id,
            Titel = project.Titel,
            Beschrijving = project.Beschrijving,
            Categorie = project.Categorie,
            GitHubUrl = project.GitHubUrl,
            Datum = project.Datum
        };
    }

    // Wijzigt een bestaand project.
    // Geeft true terug als het gelukt is en false als het id niet bestaat.
    public async Task<bool> UpdateAsync(int id, ProjectUpdateDto dto)
    {
        // Zoek het project in de database.
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return false;

        // Pas de gegevens van het bestaande project aan.
        project.Titel = dto.Titel;
        project.Beschrijving = dto.Beschrijving;
        project.Categorie = dto.Categorie;
        project.GitHubUrl = dto.GitHubUrl;
        project.Datum = dto.Datum;

        // Sla de wijzigingen op.
        await _context.SaveChangesAsync();

        return true;
    }

    // Verwijdert een project op basis van het id.
    // Geeft false terug als het project niet bestaat.
    public async Task<bool> DeleteAsync(int id)
    {
        // Zoek eerst het project.
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
            return false;

        // Markeer het project om verwijderd te worden.
        _context.Projects.Remove(project);

        // Voer de verwijdering uit in de database.
        await _context.SaveChangesAsync();

        return true;
    }
}