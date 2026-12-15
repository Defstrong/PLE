namespace Domain.Entities;

public sealed class RawSource : BaseEntity
{
    public string Text { get; set; }
    
    public List<string>? Files { get; set; }
}