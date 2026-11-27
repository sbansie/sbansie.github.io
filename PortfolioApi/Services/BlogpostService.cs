using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.DTOs;
using PortfolioApi.Models;

namespace PortfolioApi.Services;

public class BlogpostService
{
    // DbContext om via EF Core met de database te werken.
    private readonly PortfolioDbContext _context;

    // Dependency Injection:
    // PortfolioDbContext wordt door ASP.NET Core meegegeven.
    public BlogpostService(PortfolioDbContext context)
    {
        _context = context;
    }

    // Haalt alle blogposts uit de database op.
    // Zet Blogpost entities om naar BlogpostDto's.
    public async Task<List<BlogpostDto>> GetAllAsync()
    {
        return await _context.Blogposts
            .Select(blogpost => new BlogpostDto
            {
                Id = blogpost.Id,
                Titel = blogpost.Titel,
                Inhoud = blogpost.Inhoud,
                Publicatiedatum = blogpost.Publicatiedatum
            })
            .ToListAsync();
    }

    // Haalt één blogpost op aan de hand van het id.
    // Geeft null terug als de blogpost niet bestaat.
    public async Task<BlogpostDto?> GetByIdAsync(int id)
    {
        var blogpost = await _context.Blogposts.FindAsync(id);

        if (blogpost == null)
            return null;

        // Zet de Blogpost entity om naar een BlogpostDto.
        return new BlogpostDto
        {
            Id = blogpost.Id,
            Titel = blogpost.Titel,
            Inhoud = blogpost.Inhoud,
            Publicatiedatum = blogpost.Publicatiedatum
        };
    }

    // Maakt een nieuwe blogpost aan.
    // De gegevens komen binnen via BlogpostCreateDto.
    public async Task<BlogpostDto> CreateAsync(BlogpostCreateDto dto)
    {
        // Zet de DTO om naar een Blogpost entity.
        var blogpost = new Blogpost
        {
            Titel = dto.Titel,
            Inhoud = dto.Inhoud,
            Publicatiedatum = dto.Publicatiedatum
        };

        // Voeg de blogpost toe aan EF Core.
        _context.Blogposts.Add(blogpost);

        // Sla de blogpost daadwerkelijk op in SQL Server.
        await _context.SaveChangesAsync();

        // Geef de opgeslagen blogpost terug als DTO.
        return new BlogpostDto
        {
            Id = blogpost.Id,
            Titel = blogpost.Titel,
            Inhoud = blogpost.Inhoud,
            Publicatiedatum = blogpost.Publicatiedatum
        };
    }

    // Wijzigt een bestaande blogpost.
    // Geeft true terug als de update is gelukt.
    // Geeft false terug als de blogpost niet bestaat.
    public async Task<bool> UpdateAsync(int id, BlogpostUpdateDto dto)
    {
        // Zoek de blogpost op id.
        var blogpost = await _context.Blogposts.FindAsync(id);

        if (blogpost == null)
            return false;

        // Pas de bestaande gegevens aan.
        blogpost.Titel = dto.Titel;
        blogpost.Inhoud = dto.Inhoud;
        blogpost.Publicatiedatum = dto.Publicatiedatum;

        // Sla de wijzigingen op in de database.
        await _context.SaveChangesAsync();

        return true;
    }

    // Verwijdert een blogpost op basis van het id.
    // Geeft false terug als de blogpost niet bestaat.
    public async Task<bool> DeleteAsync(int id)
    {
        // Zoek eerst de blogpost.
        var blogpost = await _context.Blogposts.FindAsync(id);

        if (blogpost == null)
            return false;

        // Markeer de blogpost om verwijderd te worden.
        _context.Blogposts.Remove(blogpost);

        // Voer de verwijdering uit in SQL Server.
        await _context.SaveChangesAsync();

        return true;
    }
}