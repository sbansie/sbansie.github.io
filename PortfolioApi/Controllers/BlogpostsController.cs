using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

[ApiController] // Geeft aan dat dit een API-controller is.
[Route("api/[controller]")] // Route wordt /api/Blogposts.
public class BlogpostsController : ControllerBase
{
    // De controller gebruikt de BlogpostService.
    private readonly BlogpostService _blogpostService;

    // Dependency Injection:
    // ASP.NET Core geeft automatisch een BlogpostService mee.
    public BlogpostsController(BlogpostService blogpostService)
    {
        _blogpostService = blogpostService;
    }

    // GET /api/Blogposts
    // Haalt alle blogposts op.
    [HttpGet]
    public async Task<ActionResult<List<BlogpostDto>>> GetAll()
    {
        var blogposts = await _blogpostService.GetAllAsync();

        // 200 OK met een lijst van blogposts.
        return Ok(blogposts);
    }

    // GET /api/Blogposts/{id}
    // Haalt één blogpost op via het id.
    [HttpGet("{id}")]
    public async Task<ActionResult<BlogpostDto>> GetById(int id)
    {
        var blogpost = await _blogpostService.GetByIdAsync(id);

        // Als de blogpost niet bestaat: 404 Not Found.
        if (blogpost == null)
            return NotFound();

        // Als de blogpost wel bestaat: 200 OK + data.
        return Ok(blogpost);
    }

    // POST /api/Blogposts
    // Maakt een nieuwe blogpost aan.
    [HttpPost]
    public async Task<ActionResult<BlogpostDto>> Create(BlogpostCreateDto dto)
    {
        var blogpost = await _blogpostService.CreateAsync(dto);

        // 201 Created.
        // Verwijst ook naar de GetById-route van de nieuwe blogpost.
        return CreatedAtAction(
            nameof(GetById),
            new { id = blogpost.Id },
            blogpost
        );
    }

    // PUT /api/Blogposts/{id}
    // Wijzigt een bestaande blogpost.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, BlogpostUpdateDto dto)
    {
        var success = await _blogpostService.UpdateAsync(id, dto);

        // Als de blogpost niet bestaat: 404.
        if (!success)
            return NotFound();

        // Update gelukt, maar er wordt geen data teruggestuurd.
        return NoContent();
    }

    // DELETE /api/Blogposts/{id}
    // Verwijdert een blogpost.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _blogpostService.DeleteAsync(id);

        // Als de blogpost niet bestaat: 404.
        if (!success)
            return NotFound();

        // Verwijderen gelukt, geen response body.
        return NoContent();
    }
}