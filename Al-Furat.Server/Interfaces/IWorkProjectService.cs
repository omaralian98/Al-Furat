using Al_Furat.Server.Dtos;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IWorkProjectService : IGenericService<WorkProject, WorkProjectDto>
{
    public Task<WorkProjectDto> AddWorkProjectTranslationAsync(int projectId, WorkProjectTranslation content);
    public Task<bool> RemoveWorkProjectTranslationAsync(int projectId, int contentId);
}
