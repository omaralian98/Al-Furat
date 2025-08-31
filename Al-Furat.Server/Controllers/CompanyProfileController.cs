using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CompanyProfileController(ICompanyProfileService companyProfileService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<CompanyProfileDto>> GetCompanyProfile()
    {
        var profile = await companyProfileService.GetCompanyProfile();
        if (profile is null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    [HttpPut]
    public async Task<ActionResult<CompanyProfileDto>> SetCompanyProfileDto(SetCompanyProfileDto setCompanyProfileDto)
    {
        var profile = await companyProfileService.SetCompanyProfile(setCompanyProfileDto);

        return Ok(profile);
    }
}
