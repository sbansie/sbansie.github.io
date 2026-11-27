using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Models;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Database
builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Eigen services uit opdracht 3
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<BlogpostService>();

// ASP.NET Core Identity
builder.Services
    .AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>()
    .AddDefaultTokenProviders();

// Authentication
builder.Services.AddAuthentication(
    IdentityConstants.ApplicationScheme
);

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "CanEdit",
        policy => policy.RequireRole("Editor", "Admin")
    );
});

// Swagger
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger alleen in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Eerst authenticatie
app.UseAuthentication();

// Daarna autorisatie
app.UseAuthorization();

// Controllers/routes activeren
app.MapControllers();

// Rollen + Editor/Admin aanmaken
await DbSeeder.SeedRolesAndUsersAsync(app.Services);

app.Run();

// Nodig voor later testen
public partial class Program
{
}