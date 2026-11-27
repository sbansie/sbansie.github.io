using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogpostsController : ControllerBase
{
    private readonly BlogpostService _blogpostService;

    public BlogpostsController(BlogpostService blogpostService)
    {
        _blogpostService = blogpostService;
    }

    // GET: api/Blogposts
    // Iedereen mag blogposts bekijken
    [HttpGet]
    public async Task<ActionResult<List<BlogpostDto>>> GetAll()
    {
        var blogposts =
            await _blogpostService.GetAllAsync();

        return Ok(blogposts);
    }

    // GET: api/Blogposts/1
    // Iedereen mag één blogpost bekijken
    [HttpGet("{id}")]
    public async Task<ActionResult<BlogpostDto>> GetById(int id)
    {
        var blogpost =
            await _blogpostService.GetByIdAsync(id);

        if (blogpost == null)
        {
            return NotFound();
        }

        return Ok(blogpost);
    }

    // POST: api/Blogposts
    // Alleen Editor en Admin mogen blogposts toevoegen
    [Authorize(Policy = "CanEdit")]
    [HttpPost]
    public async Task<ActionResult<BlogpostDto>> Create(
        BlogpostCreateDto dto)
    {
        var blogpost =
            await _blogpostService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = blogpost.Id },
            blogpost
        );
    }

    // PUT: api/Blogposts/1
    // Alleen Editor en Admin mogen blogposts wijzigen
    [Authorize(Policy = "CanEdit")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        BlogpostUpdateDto dto)
    {
        var success =
            await _blogpostService.UpdateAsync(id, dto);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/Blogposts/1
    // Alleen Editor en Admin mogen blogposts verwijderen
    [Authorize(Policy = "CanEdit")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success =
            await _blogpostService.DeleteAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}