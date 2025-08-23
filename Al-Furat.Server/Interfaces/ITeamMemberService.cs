using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.TeamMembers;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface ITeamMemberService : IGenericService<TeamMember, TeamMemberDto, UpdateTeamMemberDto, CreateTeamMemberDto>
{
    public Task<TeamMemberDto> AddTeamMemberTranslationAsync(int memberId, TeamMemberTranslation content);
    public Task<bool> RemoveTeamMemberTranslationAsync(int memberId, int contentId);
}
