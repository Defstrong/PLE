namespace Domain.Entities;

public class ChangeHistory
{
    public Guid Id { get; set; }
    
    public Guid KnowledgeId { get; set; }
    
    public List<string>  OldContent { get; set; }
    
    public List<string>  NewContent { get; set; }
    
    public string MeaningChanges { get; set; }
}