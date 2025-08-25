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
    public async Task<ActionResult<IEnumerable<WorkProject>>> GetWorkProjects([FromQuery]QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default)
    {
        var projects = await workProjectService.GetAllAsync(queryParametersDto, cancellationToken);
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkProject>> GetWorkProject(int id, CancellationToken cancellationToken = default)
    {
        var project = await workProjectService.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<WorkProject>> CreateWorkProject(WorkProject project, CancellationToken cancellationToken = default)
    {
        var createdProject = await workProjectService.CreateAsync(project, cancellationToken);
        return CreatedAtAction(nameof(GetWorkProject), new { id = createdProject.Id }, createdProject);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWorkProject(int id, WorkProject project, CancellationToken cancellationToken = default)
    {
        if (id != project.Id)
        {
            return BadRequest();
        }

        var updatedProject = await workProjectService.UpdateAsync(project, cancellationToken);
        return Ok(updatedProject);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWorkProject(int id, CancellationToken cancellationToken = default)
    {
        var result = await workProjectService.DeleteAsync(id, cancellationToken);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
