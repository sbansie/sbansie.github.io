using Microsoft.EntityFrameworkCore; 
using PortfolioApi.Models; 

namespace PortfolioApi.Data; 

public class PortfolioDbContext : DbContext
{
    // Constructor van de DbContext.
    // De database-instellingen worden via dependency injection meegegeven.
    public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
        : base(options) // Geeft de instellingen door aan de standaard DbContext van EF Core.
    {
    }

    // Geeft EF Core toegang tot de Project-entities.
    // Hiermee kunnen projecten worden opgehaald, toegevoegd, aangepast en verwijderd.
    public DbSet<Project> Projects { get; set; }

    // Geeft EF Core toegang tot de Blogpost-entities.
    // Hiermee kunnen blogposts worden opgehaald, toegevoegd, aangepast en verwijderd.
    public DbSet<Blogpost> Blogposts { get; set; }
}