using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class TeamMemberService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    : GenericService<TeamMember, TeamMemberDto>(context, member => Convert(member, httpContextAccessor)), ITeamMemberService
{
    private readonly ApplicationDbContext _context = context;

    public override async Task<List<TeamMemberDto>> GetAllAsync()
    {
        return await DbSet
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .Select(x => Convert(x, httpContextAccessor))
            .ToListAsync();
    }

    public override async Task<TeamMemberDto?> GetByIdAsync(int id)
    {
        var entity = await DbSet
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .FirstOrDefaultAsync(t => t.Id == id);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<TeamMemberDto> AddTeamMemberTranslationAsync(int memberId, TeamMemberTranslation content)
    {
        var member = await DbSet
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .FirstOrDefaultAsync(t => t.Id == memberId);

        if (member is null)
        {
            throw new ArgumentException("Team member not found");
        }

        member.TeamMemberTranslations.Add(content);
        await _context.SaveChangesAsync();

        return Convert(member, httpContextAccessor);
    }

    public async Task<bool> RemoveTeamMemberTranslationAsync(int memberId, int contentId)
    {
        var member = await DbSet
            .Include(t => t.SocialLinks)
            .Include(t => t.ProfileImage)
            .FirstOrDefaultAsync(t => t.Id == memberId);

        var content = member?.TeamMemberTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        member?.TeamMemberTranslations.Remove(content);
        await _context.SaveChangesAsync();
        return true;
    }

    private static TeamMemberDto Convert(TeamMember teamMember, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation = teamMember.TeamMemberTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
                          teamMember.TeamMemberTranslations.FirstOrDefault();

        return new TeamMemberDto(
            teamMember.Id,
            teamMember.Email,
            teamMember.Phone,
            ImageDto.Convert(teamMember.ProfileImage),
            teamMember.SocialLinks.Select(SocialLinkDto.Convert).ToList(),
            requestedCultureCode.ToString(),
            translation.Name,
            translation.Role,
            translation.Bio
        );
    }
}
