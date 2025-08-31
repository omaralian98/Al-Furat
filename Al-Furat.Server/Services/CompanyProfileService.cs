using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Enums;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class CompanyProfileService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    : ICompanyProfileService
{
    public async Task<CompanyProfileDto?> GetCompanyProfile()
    {
        var profile = await context.CompanyProfiles
            .Include(c => c.SocialLinks)
            .FirstOrDefaultAsync();

        return profile is null
            ? null
            : Convert(profile, httpContextAccessor);
    }

    public async Task<CompanyProfileDto> SetCompanyProfile(SetCompanyProfileDto setCompanyProfileDto)
    {
        var profile = await context.CompanyProfiles
            .Include(c => c.SocialLinks)
            .FirstOrDefaultAsync() ?? new CompanyProfile();

        profile.Email = setCompanyProfileDto.Email;
        profile.Phone = setCompanyProfileDto.Phone;

        if (setCompanyProfileDto.SocialLinks is not null && setCompanyProfileDto.SocialLinks.Count > 0)
        {
            profile.SocialLinks.Clear();
            foreach (var socialLinkDto in setCompanyProfileDto.SocialLinks)
            {
                if (Enum.TryParse(socialLinkDto.Platform, ignoreCase: true, out Platform platform) == false)
                {
                    platform = Platform.Other;
                }

                profile.SocialLinks.Add(new SocialLink()
                {
                    Platform = platform,
                    Url = socialLinkDto.Url
                });
            }
        }

        if (setCompanyProfileDto.Translations is not null && setCompanyProfileDto.Translations.Count > 0)
        {
            profile.CompanyProfileTranslations.Clear();
            foreach (var translationDto in setCompanyProfileDto.Translations)
            {
                if (Enum.TryParse(translationDto.LanguageCode, ignoreCase: true, out LanguageCode languageCode) ==
                    false)
                {
                    continue;
                }

                profile.CompanyProfileTranslations.Add(new CompanyProfileTranslation()
                {
                    LanguageCode = languageCode,
                    Name = translationDto.Name,
                    Location = translationDto.Location,
                });
            }
        }

        context.CompanyProfiles.Update(profile);
        await context.SaveChangesAsync();
        
        return Convert(profile, httpContextAccessor);
    }

    private static CompanyProfileDto Convert(CompanyProfile companyProfile, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            companyProfile.CompanyProfileTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            companyProfile.CompanyProfileTranslations.FirstOrDefault();

        return new CompanyProfileDto(
            companyProfile.Email,
            companyProfile.Phone,
            translation?.Name,
            translation?.Location,
            companyProfile.SocialLinks.Select(x => new SocialLinkDto(x.Platform.ToString(), x.Url)).ToList(),
            companyProfile.CompanyProfileTranslations.Select(trans => new CompanyProfileTranslationDto(trans.LanguageCode.ToString(),
                trans.Name, trans.Location)).ToList()
        );
    }
}