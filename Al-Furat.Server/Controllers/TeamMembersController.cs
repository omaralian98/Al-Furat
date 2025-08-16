using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController(ITeamMemberService teamMemberService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamMember>>> GetTeamMembers()
    {
        var members = await teamMemberService.GetAllAsync();
        return Ok(members);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<TeamMember>> GetTeamMember(int id)
    {
        var member = await teamMemberService.GetByIdAsync(id);
        if (member is null)
        {
            return NotFound();
        }

        return Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<TeamMember>> CreateTeamMember(TeamMember member)
    {
        var createdMember = await teamMemberService.CreateAsync(member);
        return CreatedAtAction(nameof(GetTeamMember), new { id = createdMember.Id }, createdMember);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTeamMember(int id, TeamMember member)
    {
        if (id != member.Id)
        {
            return BadRequest();
        }

        var updatedMember = await teamMemberService.UpdateAsync(member);
        return Ok(updatedMember);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeamMember(int id)
    {
        var result = await teamMemberService.DeleteAsync(id);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/localized-content")]
    public async Task<ActionResult<TeamMember>> AddTeamMemberTranslation(int id, TeamMemberTranslation content)
    {
        try
        {
            var member = await teamMemberService.AddTeamMemberTranslationAsync(id, content);
            return Ok(member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}/localized-content/{contentId}")]
    public async Task<IActionResult> RemoveTeamMemberTranslation(int id, int contentId)
    {
        var result = await teamMemberService.RemoveTeamMemberTranslationAsync(id, contentId);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
