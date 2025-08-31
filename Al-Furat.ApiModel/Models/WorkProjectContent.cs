namespace Al_Furat.ApiModel.Models;

public class WorkProjectContent : Entity
{
    public int WorkProjectTranslationId { get; set; }
    public virtual WorkProjectTranslation WorkProjectTranslation { get; set; }

    public virtual ICollection<WorkProjectContentBlock> WorkProjectContentBlocks { get; set; } = [];
}