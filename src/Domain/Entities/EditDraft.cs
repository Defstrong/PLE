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
    public string? Title { get; init; }

    /// <summary>
    ///  Core idea of knowledge.
    /// </summary>
    public string? CoreIdea { get; init; }

    /// <summary>
    ///     Breaking changes context.
    /// </summary>
    public string? Context { get; init; }

    /// <summary>
    ///     Knowledge content for example text, files, pictures.
    /// </summary>
    public IReadOnlyCollection<string> ContentToAdd
    {
        get => _contentToAdd.AsReadOnly();
        init => _contentToAdd = [.. value];
    }

    public IReadOnlyCollection<string>  ContentToRemove
    {
        get => _contentToRemove.AsReadOnly();
        init => _contentToRemove = [.. value];
    }

    /// <summary>
    ///     Raw sources which run through AI but very necessary for final context and content.
    /// </summary>
    public IReadOnlyCollection<RawSource> RawSourcesToAdd
    {
        get => _rawSourcesToAdd.AsReadOnly();
        init => _rawSourcesToAdd = [.. value];
    }

    public IReadOnlyCollection<RawSource> RawSourcesToRemove
    {
        get => _rawSourcesToRemove.AsReadOnly();
        init => _rawSourcesToRemove = [.. value];
    }

    /// <summary>
    ///     Context where I can you this knowledge.
    /// </summary>
    public string? WhenUsefully { get; init; }

    /// <summary>
    ///     Meaning difference from the current version.
    /// </summary>
    public string? MeaningChanges { get; init; }

    public bool IsEmpty()
    {
        return Title is null &&
               CoreIdea is null &&
               ContentToAdd.Count +
               ContentToRemove.Count +
               RawSourcesToAdd.Count +
               RawSourcesToRemove.Count == 0 &&
               WhenUsefully is null;
    }
}