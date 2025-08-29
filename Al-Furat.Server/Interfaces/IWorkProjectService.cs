using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.WorkProjects;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IWorkProjectService : IGenericService<WorkProject, WorkProjectDto, UpdateWorkProjectDto, CreateWorkProjectDto>;
