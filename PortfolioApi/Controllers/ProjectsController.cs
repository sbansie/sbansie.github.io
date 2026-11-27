using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

[ApiController] // Geeft aan dat dit een API-controller is.
[Route("api/[controller]")] // Route wordt /api/Projects.
public class ProjectsController : ControllerBase
{
    // Dependency van deze controller.
    private readonly ProjectService _projectService;

    // Constructor injection:
    // ASP.NET Core geeft automatisch ProjectService mee.
    public ProjectsController(ProjectService projectService)
    {
        _projectService = projectService;
    }

    // GET /api/Projects
    // Haalt alle projecten op.
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll()
    {
        var projects = await _projectService.GetAllAsync();

        // 200 OK + lijst met projecten.
        return Ok(projects);
    }

    // GET /api/Projects/{id}
    // Haalt één project op via id.
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);

        // Project bestaat niet.
        if (project == null)
            return NotFound();

        // 200 OK + project.
        return Ok(project);
    }

    // POST /api/Projects
    // Maakt een nieuw project aan.
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(ProjectCreateDto dto)
    {
        var project = await _projectService.CreateAsync(dto);

        // 201 Created.
        // Verwijst naar GetById van het nieuwe project.
        return CreatedAtAction(
            nameof(GetById),
            new { id = project.Id },
            project
        );
    }

    // PUT /api/Projects/{id}
    // Past een bestaand project aan.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProjectUpdateDto dto)
    {
        var success = await _projectService.UpdateAsync(id, dto);

        // Project bestaat niet.
        if (!success)
            return NotFound();

        // 204 No Content.
        return NoContent();
    }

    // DELETE /api/Projects/{id}
    // Verwijdert een project.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _projectService.DeleteAsync(id);

        // Project bestaat niet.
        if (!success)
            return NotFound();

        // 204 No Content.
        return NoContent();
    }
}