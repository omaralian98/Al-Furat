using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface ITeamMemberService : IGenericService<TeamMember>
{
    public Task<TeamMember> AddLocalizedContentAsync(int memberId, LocalizedContent content);
    public Task<bool> RemoveLocalizedContentAsync(int memberId, int contentId);
}
