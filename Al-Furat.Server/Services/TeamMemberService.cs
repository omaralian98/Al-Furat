using Al_Furat.Server.Data;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class TeamMemberService(ApplicationDbContext context) : GenericService<TeamMember>(context), ITeamMemberService
{
    public override async Task<List<TeamMember>> GetAllAsync()
    {
        return await DbSet
            .Include(t => t.SocialLinks)
            .Include(t => t.TeamMemberTranslations)
            .ToListAsync();
    }

    public override async Task<TeamMember?> GetByIdAsync(int id)
    {
        return await DbSet
            .Include(t => t.SocialLinks)
            .Include(t => t.TeamMemberTranslations)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TeamMember> AddLocalizedContentAsync(int memberId, LocalizedContent content)
    {
        var member = await GetByIdAsync(memberId);
        if (member is null)
        {
            throw new ArgumentException("Team member not found");
        }

        member.TeamMemberTranslations.Add(content);
        await Context.SaveChangesAsync();
        return member;
    }

    public async Task<bool> RemoveLocalizedContentAsync(int memberId, int contentId)
    {
        var member = await GetByIdAsync(memberId);

        var content = member?.TeamMemberTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        member?.TeamMemberTranslations.Remove(content);
        await Context.SaveChangesAsync();
        return true;
    }
} 
 
 
 