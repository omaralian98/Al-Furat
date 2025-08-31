using Al_Furat.Contracts.Dtos;

namespace Al_Furat.Contracts.Interfaces;

public interface ICompanyProfileService
{
    public Task<CompanyProfileDto?> GetCompanyProfile();
    public Task<CompanyProfileDto> SetCompanyProfile(SetCompanyProfileDto setCompanyProfileDto);
}