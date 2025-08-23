using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.TeamMembers;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class TeamMemberService(
    ApplicationDbContext context,
    IImageService imageService,
    IHttpContextAccessor httpContextAccessor)
    : ITeamMemberService
{
    public async Task<List<TeamMemberDto>> GetAllAsync()
    {
        return await context.TeamMembers
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .Select(x => Convert(x, httpContextAccessor))
            .ToListAsync();
    }

    public async Task<TeamMemberDto?> GetByIdAsync(int id)
    {
        var member = await GetTeamMemberByIdOrDefault(id);

        return member is null ? null : Convert(member, httpContextAccessor);
    }

    public async Task<TeamMemberDto> CreateAsync(CreateTeamMemberDto createDto)
    {
        var member = new TeamMember()
        {
            Email = createDto.Email,
            Phone = createDto.Phone
        };

        if (createDto.SocialLinks is not null && createDto.SocialLinks.Count > 0)
        {
            foreach (var createDtoSocialLink in createDto.SocialLinks)
            {
                if (Enum.TryParse(createDtoSocialLink.Platform, ignoreCase: true, out Platform platform) == false)
                {
                    platform = Platform.Other;
                }

                member.SocialLinks.Add(new SocialLink()
                {
                    Platform = platform,
                    Url = createDtoSocialLink.Url
                });
            }
        }

        bool isNameProvided = false;

        if (createDto.Translations is null || createDto.Translations.Count < 0)
        {
            throw new ArgumentException("At least one translation is required.");
        }

        foreach (var createDtoTranslation in createDto.Translations)
        {
            if (Enum.TryParse(createDtoTranslation.LanguageCode, ignoreCase: true, out LanguageCode languageCode) ==
                false)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(createDtoTranslation.Name) == false)
            {
                isNameProvided = true;
            }

            member.TeamMemberTranslations.Add(new TeamMemberTranslation()
            {
                LanguageCode = languageCode,
                Name = createDtoTranslation.Name ?? string.Empty,
                Role = createDtoTranslation.Role,
                Bio = createDtoTranslation.Bio,
            });
        }

        if (isNameProvided == false)
        {
            throw new ArgumentException("The name must be valid name");
        }

        if (createDto.ProfileImage is not null)
        {
            try
            {
                var newProfileImage =
                    await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: createDto.ProfileImage));
                member.ProfileImage = newProfileImage;
                member.ProfileImageId = newProfileImage.Id;
            }
            catch
            {
                throw;
            }
        }

        await context.TeamMembers.AddAsync(member);
        await context.SaveChangesAsync();

        return Convert(member, httpContextAccessor);
    }

    public async Task<TeamMemberDto> UpdateAsync(UpdateTeamMemberDto updateDto)
    {
        var member = await GetTeamMemberByIdOrDefault(updateDto.Id);
        if (member is null)
        {
            throw new ArgumentException("Team member not found");
        }

        member.Email = updateDto.Email;
        member.Phone = updateDto.Phone;

        member.SocialLinks.Clear();
        if (updateDto.SocialLinks is not null && updateDto.SocialLinks.Count > 0)
        {
            foreach (var updateDtoSocialLink in updateDto.SocialLinks)
            {
                if (Enum.TryParse(updateDtoSocialLink.Platform, ignoreCase: true, out Platform platform) == false)
                {
                    platform = Platform.Other;
                }

                member.SocialLinks.Add(new SocialLink()
                {
                    Platform = platform,
                    Url = updateDtoSocialLink.Url
                });
            }
        }

        member.TeamMemberTranslations.Clear();
        if (updateDto.Translations is not null && updateDto.Translations.Count > 0)
        {
            foreach (var updateDtoTranslation in updateDto.Translations)
            {
                if (Enum.TryParse(updateDtoTranslation.LanguageCode, ignoreCase: true, out LanguageCode languageCode) == false)
                {
                    continue;
                }

                member.TeamMemberTranslations.Add(new TeamMemberTranslation()
                {
                    LanguageCode = languageCode,
                    Name = updateDtoTranslation.Name ?? string.Empty,
                    Role = updateDtoTranslation.Role,
                    Bio = updateDtoTranslation.Bio,
                });
            }
        }

        int? imageIdToDelete = null;

        if (updateDto.ProfileImage is not null)
        {
            try
            {
                var newProfileImage =
                    await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: updateDto.ProfileImage));
                member.ProfileImage = newProfileImage;
                member.ProfileImageId = newProfileImage.Id;

                imageIdToDelete = member.ProfileImage?.Id;
            }
            catch
            {
                throw;
            }
        }

        context.TeamMembers.Update(member);
        await context.SaveChangesAsync();

        if (imageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(imageIdToDelete.Value);
        }

        return Convert(member, httpContextAccessor);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var member = await GetTeamMemberByIdOrDefault(id);
        if (member is null)
        {
            return false;
        }

        context.Remove(member);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return (await GetTeamMemberByIdOrDefault(id)) is not null;
    }

    public async Task<TeamMemberDto> AddTeamMemberTranslationAsync(int memberId, TeamMemberTranslation content)
    {
        var member = await GetTeamMemberByIdOrDefault(memberId);

        if (member is null)
        {
            throw new ArgumentException("Team member not found");
        }

        member.TeamMemberTranslations.Add(content);
        await context.SaveChangesAsync();

        return Convert(member, httpContextAccessor);
    }

    public async Task<bool> RemoveTeamMemberTranslationAsync(int memberId, int contentId)
    {
        var member = await GetTeamMemberByIdOrDefault(memberId);

        var content = member?.TeamMemberTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        member?.TeamMemberTranslations.Remove(content);
        await context.SaveChangesAsync();
        return true;
    }

    private async Task<TeamMember?> GetTeamMemberByIdOrDefault(int id)
    {
        return await context.TeamMembers
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    private static TeamMemberDto Convert(TeamMember teamMember, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            teamMember.TeamMemberTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            teamMember.TeamMemberTranslations.FirstOrDefault();

        return new TeamMemberDto(
            teamMember.Id,
            teamMember.Email,
            teamMember.Phone,
            ImageDto.Convert(teamMember.ProfileImage),
            teamMember.SocialLinks.Select(SocialLinkDto.Convert).ToList(),
            requestedCultureCode.ToString(),
            translation?.Name,
            translation?.Role,
            translation?.Bio
        );
    }
}