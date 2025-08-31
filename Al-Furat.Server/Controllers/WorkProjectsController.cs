using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.WorkProjects;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WorkProjectsController(IWorkProjectService workProjectService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<WorkProjectDto>>> GetWorkProjects([FromQuery]QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default)
    {
        var projects = await workProjectService.GetAllAsync(queryParametersDto, cancellationToken);
        return Ok(projects);
    }
    
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<WorkProjectDto>> GetWorkProject(int id, CancellationToken cancellationToken = default)
    {
        var project = await workProjectService.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<WorkProjectDto>> CreateWorkProject([FromForm]CreateWorkProjectDto project, CancellationToken cancellationToken = default)
    {
        var createdProject = await workProjectService.CreateAsync(project, cancellationToken);
        return CreatedAtAction(nameof(GetWorkProject), new { id = createdProject.Id }, createdProject);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateWorkProject([FromForm]UpdateWorkProjectDto project, CancellationToken cancellationToken = default)
    {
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
