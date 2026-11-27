using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectService _projectService;

    public ProjectsController(ProjectService projectService)
    {
        _projectService = projectService;
    }

    // GET: api/Projects
    // Iedereen mag projecten bekijken
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll()
    {
        var projects = await _projectService.GetAllAsync();

        return Ok(projects);
    }

    // GET: api/Projects/1
    // Iedereen mag één project bekijken
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    // POST: api/Projects
    // Alleen Editor en Admin mogen projecten toevoegen
    [Authorize(Policy = "CanEdit")]
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(ProjectCreateDto dto)
    {
        var project = await _projectService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = project.Id },
            project
        );
    }

    // PUT: api/Projects/1
    // Alleen Editor en Admin mogen projecten wijzigen
    [Authorize(Policy = "CanEdit")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        ProjectUpdateDto dto)
    {
        var success =
            await _projectService.UpdateAsync(id, dto);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/Projects/1
    // Alleen Editor en Admin mogen projecten verwijderen
    [Authorize(Policy = "CanEdit")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success =
            await _projectService.DeleteAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}