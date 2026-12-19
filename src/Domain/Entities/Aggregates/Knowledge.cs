using Domain.Enums;

namespace Domain.Entities.Aggregates;

public sealed class Knowledge : BaseEntity
{
    private List<string> _content = [];
    private List<RawSource> _rawSources = [];
    
    private Knowledge(string title, string coreIdea, List<string> content)
    {
        Title = title;
        CoreIdea = coreIdea;
        Content = content;
        Status = KnowledgeStatus.Draft;
    }
    
    public string Title { get; private set; }
    
    public string CoreIdea { get; private set; }

    /// <summary>
    ///     Knowledge content for example text (.md),
    ///     files, pictures (jpg, png etc.) (but just path of those).
    /// </summary>
    // TODO: Create private property and change List to IReadonlyCollection
    public IReadOnlyCollection<string> Content
    {
        get => _content;
        private set => _content = value.ToList();
    }
    
    /// <summary>
    ///     Knowledge status for example Archive,
    ///     Draft, Active, InProcess (AI computing or similar things).
    /// </summary>
    public KnowledgeStatus Status { get; private set; }
    
    public string WhenUsefull { get; private set; }
    
    /// <summary>
    ///     Edit draft with breaking changes.
    /// </summary>
    public EditDraft? EditDraft { get; private set; }

    /// <summary>
    ///     Raw sources from that we make clear knowledge.
    /// </summary>
    // TODO: Create private property and change List to IReadonlyCollection
    public IReadOnlyCollection<RawSource> RawSources
    {
        get => _rawSources;
        private set => _rawSources = value.ToList();
    }

    /// <summary>
    ///     Create simple Knowledge with basical params.
    /// </summary>
    public static Knowledge Create(string title, string coreIdea, List<string> content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(coreIdea);
        ArgumentNullException.ThrowIfNull(content);
        
        return new Knowledge(title, coreIdea, content);
    }

    /// <summary>
    ///     Breaking changes.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="coreIdea"></param>
    /// <param name="content"></param>
    /// <exception cref="ArgumentException"></exception>
    public void MinorEdit(string? title = null, string? coreIdea = null, List<string>? content = null)
    {
        CheckAvailableStatusForEdit();
        
        if(title?.Trim().Length == 0)
            throw new ArgumentException("Title must not be empty or should be null");
        if(coreIdea?.Trim().Length == 0)
            throw new ArgumentException("Core idea must not be empty or should be null");
        if(content?.Count == 0)
            throw new ArgumentException("Content must not be empty or should be null");
        
        Title = title ?? Title;
        CoreIdea = coreIdea ?? CoreIdea;
        Content = content ?? Content;
    }
    
    public void Archived()
    {
        CheckActiveStatus();
        
        Status = KnowledgeStatus.Archived;
    }

    public void Restore()
    {
        if (Status != KnowledgeStatus.Archived)
            throw new InvalidOperationException("That is not archived");
        
        Status = KnowledgeStatus.Active;
    }
    
    // Unit test scenarios:
    // 1) If Knowledge not Active  ->  InvalidOperationException("Knowledge should be Active or Draft")
    // 2) If Knowledge not Draft ->  InvalidOperationException("Knowledge should be Active or Draft")
    // 3) If status = Draft. Add raw source -> _rawSources + 1 raw source (direct);
    // 4) If status != Draft. Add raw source -> check _rawSources not change (.
    //
    // 5) If status == Active. Add raw source where we don't have it in ToRemove -> ToAdd + 1 source;
    // 6) If status == Active. Add raw source where we have it in ToRemove -> ToRemove - 1 source;
    // 7) RawSource = null. ArgumentNullException;
    public void AddRawSource(RawSource rawSource)
    {
        CheckAvailableStatusForEdit();
        
        ArgumentNullException.ThrowIfNull(rawSource);

        switch (Status)
        {
            case KnowledgeStatus.Active: // complete implementation
                AddRawSourceActiveStatus(rawSource);
                break;
            case KnowledgeStatus.Draft: // complete implementation
                AddRawSourceDraftStatus(rawSource);
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;
        
        void AddRawSourceDraftStatus(RawSource source)
        {
            _rawSources.Add(source);
        }
    
        void AddRawSourceActiveStatus(RawSource source)
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.RawSourcesToRemove.Contains(source))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToRemove = EditDraft.RawSourcesToRemove 
                        .Where(rs => !rs.Id.Equals(source.Id)).ToList()
                };
            }
            else
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToAdd = [.. EditDraft.RawSourcesToAdd, source]
                };
            }
        }
    }

    public void RemoveRawSource(RawSource rawSource)
    {
        ArgumentNullException.ThrowIfNull(rawSource);

        switch (Status)
        {
            case KnowledgeStatus.Active:
                RemoveSourceIfActiveStatus(rawSource);
                break;
            case KnowledgeStatus.Draft:
                RemoveSourceIfDraftStatus(rawSource);
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }
        
        void RemoveSourceIfDraftStatus(RawSource source)
        {
            _rawSources.Remove(source);
        }
    
        void RemoveSourceIfActiveStatus(RawSource source)
        {
            EditDraft ??= new EditDraft();
            
            if (EditDraft.RawSourcesToAdd.Contains(source))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToAdd = EditDraft.RawSourcesToAdd
                        .Where(rs => !rs.Equals(source)).ToList()
                };
            }
            else
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToRemove = [.. EditDraft.RawSourcesToRemove, source]
                };
            }
        }
    }
    
    public void SaveEditDraft(EditDraft editDraft)
    {
        CheckActiveStatus();
        
        ArgumentNullException.ThrowIfNull(editDraft);
        
        EditDraft = editDraft;
    }
    
    /// <summary>
    ///     Apply minor changes.
    /// </summary>
    /// <param name="editDraft"></param>
    // TODO: Add checker "if we don't have changes throw exception"
    // Change method for split list (add, remove) in EditDraft
    public void ApplyEditDraft(EditDraft editDraft)
    {
        // CheckActiveStatus();
        //
        // Title = editDraft.Title ?? Title;
        // CoreIdea = editDraft.CoreIdea ?? CoreIdea;
        // Content = editDraft.Content ?? Content;
        // WhenUsefull = editDraft.WhenUserfull ?? WhenUsefull;
        // RawSources = editDraft.RawSources ?? RawSources;
    }

    public void CancleEditDraft()
    {
        CheckActiveStatus();
        
        EditDraft = null;
    }
    
    /// <summary>
    ///     From Draft to clear knowledge
    /// </summary>
    /// <exception cref="InvalidOperationException"></exception>
    public void Approve()
    {
        if(Status != KnowledgeStatus.Draft)
            throw new InvalidOperationException($"{nameof(Status)} is not draft");
        if(string.IsNullOrWhiteSpace(Title))
            throw new InvalidOperationException($"{nameof(Title)} and not be empty");
        if(string.IsNullOrWhiteSpace(CoreIdea))
            throw new InvalidOperationException($"{nameof(CoreIdea)} must not be empty");
        if(Content?.Count == 0)
            throw new InvalidOperationException($"{nameof(Content)} must not be empty");
        
        Status = KnowledgeStatus.Active;
    }
    
    private void CheckActiveStatus()
    {
        if(Status != KnowledgeStatus.Active)
            throw new InvalidOperationException("That is not active");
    }
    
    private void CheckAvailableStatusForEdit()
    {
        if (Status is not KnowledgeStatus.Active and not KnowledgeStatus.Draft)
            throw new InvalidOperationException("Knowledge should be Active or Draft");
    }
}