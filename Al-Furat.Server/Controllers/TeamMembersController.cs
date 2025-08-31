using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.TeamMembers;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TeamMembersController(ITeamMemberService teamMemberService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<TeamMemberDto>>> GetTeamMembers([FromQuery]QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default)
    {
        var members = await teamMemberService.GetAllAsync(queryParametersDto, cancellationToken);
        return Ok(members);
    }
        
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<TeamMemberDto>> GetTeamMember(int id)
    {
        var member = await teamMemberService.GetByIdAsync(id);
        if (member is null)
        {
            return NotFound();
        }

        return Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<TeamMemberDto>> CreateTeamMember([FromForm] CreateTeamMemberDto createDto, CancellationToken cancellationToken = default)
    {
        var createdMember = await teamMemberService.CreateAsync(createDto, cancellationToken);
        return CreatedAtAction(nameof(GetTeamMember), new { id = createdMember.Id }, createdMember);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateTeamMember([FromForm] UpdateTeamMemberDto updateDto, CancellationToken cancellationToken = default)
    {
        var updatedMember = await teamMemberService.UpdateAsync(updateDto, cancellationToken);
        return Ok(updatedMember);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeamMember(int id, CancellationToken cancellationToken = default)
    {
        var result = await teamMemberService.DeleteAsync(id, cancellationToken);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
