using Al_Furat.Server.Dtos;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkProjectsController(IWorkProjectService workProjectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkProject>>> GetWorkProjects()
    {
        var projects = await workProjectService.GetAllAsync();
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkProject>> GetWorkProject(int id)
    {
        var project = await workProjectService.GetByIdAsync(id);
        if (project is null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<WorkProject>> CreateWorkProject(WorkProject project)
    {
        var createdProject = await workProjectService.CreateAsync(project);
        return CreatedAtAction(nameof(GetWorkProject), new { id = createdProject.Id }, createdProject);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWorkProject(int id, WorkProject project)
    {
        if (id != project.Id)
        {
            return BadRequest();
        }

        var updatedProject = await workProjectService.UpdateAsync(project);
        return Ok(updatedProject);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWorkProject(int id)
    {
        var result = await workProjectService.DeleteAsync(id);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/gallery-images")]
    public async Task<ActionResult<WorkProject>> AddGalleryImage(int id, ImageUploadDto image)
    {
        try
        {
            var project = await workProjectService.AddGalleryImageAsync(id, image);
            return Ok(project);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}/gallery-images/{imageId}")]
    public async Task<IActionResult> RemoveGalleryImage(int id, int imageId)
    {
        var result = await workProjectService.RemoveGalleryImageAsync(id, imageId);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/localized-content")]
    public async Task<ActionResult<WorkProject>> AddWorkProjectTranslation(int id, WorkProjectTranslation content)
    {
        try
        {
            var project = await workProjectService.AddWorkProjectTranslationAsync(id, content);
            return Ok(project);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}/localized-content/{contentId}")]
    public async Task<IActionResult> RemoveWorkProjectTranslation(int id, int contentId)
    {
        var result = await workProjectService.RemoveWorkProjectTranslationAsync(id, contentId);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
