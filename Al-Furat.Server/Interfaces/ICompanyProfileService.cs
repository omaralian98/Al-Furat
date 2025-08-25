using Al_Furat.Server.Dtos;

namespace Al_Furat.Server.Interfaces;

public interface ICompanyProfileService
{
    public Task<CompanyProfileDto?> GetCompanyProfile();
    public Task<CompanyProfileDto> SetCompanyProfile(SetCompanyProfileDto setCompanyProfileDto);
}