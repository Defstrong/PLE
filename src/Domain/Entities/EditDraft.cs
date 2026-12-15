namespace Domain.Entities;

public record EditDraft
{
    private List<string> _contentToAdd = [];
    private List<string> _contentToRemove = [];
    
    private List<RawSource> _rawSourcesToAdd = [];
    private List<RawSource> _rawSourcesToRemove = [];
    
    /// <summary>
    ///     Just title.
    /// </summary>
    public string Title { get; init; }
    
    /// <summary>
    ///  Core idea of knowledge.
    /// </summary>
    public string CoreIdea { get; init; }
    
    /// <summary>
    ///     Breaking changes context.
    /// </summary>
    public string Context { get; init; }

    /// <summary>
    ///     Knowledge content for example text, files, pictures.
    /// </summary>
    public IReadOnlyCollection<string> ContentToAdd
    {
        get => _contentToAdd;
        init => _contentToAdd = value.ToList();
    }
    
    public IReadOnlyCollection<string>  ContentToRemove
    {
        get => _contentToRemove;
        init => _contentToRemove = value.ToList();
    }
    
    /// <summary>
    ///     Raw sources which run through AI but very necessary for final context and content.
    /// </summary>
    public IReadOnlyCollection<RawSource> RawSourcesToAdd
    {
        get => _rawSourcesToAdd;
        init => _rawSourcesToAdd = value.ToList();
    }
    
    public IReadOnlyCollection<RawSource> RawSourcesToRemove
    {
        get => _rawSourcesToRemove;
        init => _rawSourcesToRemove = value.ToList();
    }
    
    /// <summary>
    ///     Context where I can you this knowledge.
    /// </summary>
    public string WhenUserfull { get; init; }
    
    /// <summary>
    ///     Meaning difference from the current version.
    /// </summary>
    public string MeaningChanges { get; init; }
}