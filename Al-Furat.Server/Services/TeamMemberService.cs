using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Enums;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.TeamMembers;
using Al_Furat.Contracts.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class TeamMemberService(
    ApplicationDbContext context,
    IImageService imageService,
    IHttpContextAccessor httpContextAccessor)
    : ITeamMemberService
{
    public async Task<PagedResultDto<TeamMemberDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = QueryParametersDto.Create(queryParametersDto);

        var items = await context.TeamMembers
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var total = await context.TeamMembers.CountAsync(cancellationToken);

        List<TeamMemberDto> itemsDtos = [];

        foreach (var item in items)
        {
            itemsDtos.Add(await ConvertAsync(item));
        }

        return PagedResultDto<TeamMemberDto>.Create(
            itemsDtos,
            total,
            parameters.PageNumber,
            parameters.PageSize
        );
    }

    public async Task<TeamMemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var member = await GetTeamMemberByIdOrDefault(id, cancellationToken);

        return member is null ? null : await ConvertAsync(member);
    }

    public async Task<TeamMemberDto> CreateAsync(CreateTeamMemberDto createDto,
        CancellationToken cancellationToken = default)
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

                member.ProfileImageId = newProfileImage.Id;
            }
            catch
            {
                throw;
            }
        }

        await context.TeamMembers.AddAsync(member, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return await ConvertAsync(member);
    }

    public async Task<TeamMemberDto> UpdateAsync(UpdateTeamMemberDto updateDto,
        CancellationToken cancellationToken = default)
    {
        var member = await GetTeamMemberByIdOrDefault(updateDto.Id, cancellationToken);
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
                if (Enum.TryParse(updateDtoTranslation.LanguageCode, ignoreCase: true, out LanguageCode languageCode) ==
                    false)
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

                imageIdToDelete = member.ProfileImage?.Id;

                member.ProfileImageId = newProfileImage.Id;
            }
            catch
            {
                throw;
            }
        }

        context.TeamMembers.Update(member);
        await context.SaveChangesAsync(cancellationToken);

        if (imageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(imageIdToDelete.Value);
        }

        return await ConvertAsync(member);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var member = await GetTeamMemberByIdOrDefault(id, cancellationToken);
        if (member is null)
        {
            return false;
        }

        var imageId = member.ProfileImageId;
        context.Remove(member);
        await context.SaveChangesAsync(cancellationToken);

        if (imageId.HasValue)
        {
            await imageService.DeleteImageAsync(imageId.Value);
        }

        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return (await GetTeamMemberByIdOrDefault(id, cancellationToken)) is not null;
    }

    private Task<TeamMember?> GetTeamMemberByIdOrDefault(int id, CancellationToken cancellationToken = default)
    {
        return context.TeamMembers
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<TeamMemberDto> ConvertAsync(TeamMember teamMember)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            teamMember.TeamMemberTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            teamMember.TeamMemberTranslations.FirstOrDefault();

        List<int?> allImageIds = [teamMember.ProfileImage?.ImageId];


        var imagesLookup = await GetImageDtosLookupAsync(allImageIds);

        ImageDto? profileImageDto =
            teamMember.ProfileImage?.ImageId is { } pid && imagesLookup.TryGetValue(pid, out var pDto) ? pDto : null;

        var translationsDto = teamMember.TeamMemberTranslations
            .Select(trans =>
                new TeamMemberTranslationDto(trans.LanguageCode.ToString(), trans.Name, trans.Role, trans.Bio))
            .ToList();

        return new TeamMemberDto(
            teamMember.Id,
            translation?.Name,
            translation?.Role,
            translation?.Bio,
            teamMember.Email,
            teamMember.Phone,
            profileImageDto,
            teamMember.SocialLinks.Select(x => new SocialLinkDto(x.Platform.ToString(), x.Url)).ToList(),
            translationsDto
        );
    }

    private async Task<Dictionary<int, ImageDto?>> GetImageDtosLookupAsync(IEnumerable<int?> maybeIds)
    {
        List<int> ids = maybeIds
            .Where(id => id is > 0)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        Dictionary<int, ImageDto?> lookup = new Dictionary<int, ImageDto?>();

        if (ids.Count == 0)
        {
            return lookup;
        }

        try
        {
            var infos = await imageService.GetImagesByIdsAsync(ids);
            foreach (var info in infos)
            {
                lookup[info.Id] = new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption);
            }

            // ensure any missing ids are present with null
            foreach (var id in ids.Where(id => !lookup.ContainsKey(id)))
            {
                lookup[id] = null;
            }

            return lookup;
        }
        catch
        {
            var tasks = ids.Select(async id =>
            {
                try
                {
                    var info = await imageService.GetImageByIdAsync(id);
                    return (id,
                        info is null
                            ? null
                            : new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption));
                }
                catch
                {
                    return (id, null);
                }
            });

            (int id, ImageDto?)[] results = await Task.WhenAll(tasks);
            foreach (var (id, dto) in results)
            {
                lookup[id] = dto;
            }

            return lookup;
        }
    }
}