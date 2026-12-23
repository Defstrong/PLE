using Domain.Enums;

namespace Domain.Entities.Aggregates;

// TODO: Написать метод для AddContent, RemoveContent
public sealed class Knowledge : BaseEntity
{
    private List<string> _content = [];
    private List<RawSource> _rawSources = [];

    private Knowledge(string title, string coreIdea)
    {
        Title = title;
        CoreIdea = coreIdea;
        Status = KnowledgeStatus.Draft;
    }

    public string Title { get; private set; }

    public string CoreIdea { get; private set; }

    /// <summary>
    ///     Knowledge content for example text (.md),
    ///     files, pictures (jpg, png etc.) (but just path of those).
    /// </summary>
    public IReadOnlyCollection<string> Content => _content;

    /// <summary>
    ///     Knowledge status for example Archive,
    ///     Draft, Active, InProcess (AI computing or similar things).
    /// </summary>
    public KnowledgeStatus Status { get; private set; }

    public string? WhenUsefully { get; private set; }

    /// <summary>
    ///     Edit draft with breaking changes.
    /// </summary>
    public EditDraft? EditDraft { get; private set; }

    /// <summary>
    ///     Raw sources from that we make clear knowledge.
    /// </summary>
    public IReadOnlyCollection<RawSource> RawSources => _rawSources;

    /// <summary>
    ///     Create simple Knowledge with basical params.
    /// </summary>
    // TODO: убрать content.
    public static Knowledge Create(string title, string coreIdea, List<string> content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(coreIdea);
        ArgumentNullException.ThrowIfNull(content);

        return new Knowledge(title, coreIdea);
    }

    /// <summary>
    ///     Breaking changes.
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    // Completed
    public void MajorEdit(string? title = null, string? coreIdea = null)
    {
        if (title == null && coreIdea == null)
            return;

        if(title?.Trim().Length == 0)
            throw new ArgumentException("Title must not be empty or should be null");
        if(coreIdea?.Trim().Length == 0)
            throw new ArgumentException("Core idea must not be empty or should be null");

        switch (Status)
        {
            case KnowledgeStatus.Active:
                WhenActiveStatus();
                break;
            case KnowledgeStatus.Draft:
                WhenDraftStatus();
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void WhenActiveStatus()
        {
            EditDraft ??= new EditDraft();

            EditDraft = EditDraft with
            {
                Title = title ?? EditDraft.Title,
                CoreIdea = coreIdea ?? EditDraft.CoreIdea,
            };
        }

        void WhenDraftStatus()
        {
            Title = title ?? Title;
            CoreIdea = coreIdea ?? CoreIdea;
        }
    }

    // Completed
    public void Archived()
    {
        CheckActiveStatus();

        Status = KnowledgeStatus.Archived;
    }

    // Completed
    public void Restore()
    {
        if (Status != KnowledgeStatus.Archived)
            throw new InvalidOperationException("That is not archived");

        Status = KnowledgeStatus.Active;
    }

    // Completed
    public void AddRawSource(RawSource rawSource)
    {
        ArgumentNullException.ThrowIfNull(rawSource);

        switch (Status)
        {
            case KnowledgeStatus.Active:
                AddRawSourceActiveStatus();
                break;
            case KnowledgeStatus.Draft:
                AddRawSourceDraftStatus();
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void AddRawSourceDraftStatus()
        {
            if (_rawSources.Any(raw => raw.Id == rawSource.Id))
                return;

            _rawSources.Add(rawSource);
        }

        void AddRawSourceActiveStatus()
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.RawSourcesToRemove.Any(raw => raw.Id == rawSource.Id))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToRemove = [.. EditDraft.RawSourcesToRemove.Where(rs => !rs.Id.Equals(rawSource.Id))]
                };
            }
            else if(_rawSources.Concat(EditDraft.RawSourcesToAdd).All(raw => raw.Id != rawSource.Id))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToAdd = [.. EditDraft.RawSourcesToAdd, rawSource]
                };
            }
        }
    }

    // Completed
    public void RemoveRawSource(RawSource rawSource)
    {
        ArgumentNullException.ThrowIfNull(rawSource);

        switch (Status)
        {
            case KnowledgeStatus.Active:
                RemoveSourceIfActiveStatus();
                break;
            case KnowledgeStatus.Draft:
                RemoveSourceIfDraftStatus();
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void RemoveSourceIfDraftStatus()
        {
            _rawSources.Remove(_rawSources.FirstOrDefault(raw => raw.Id == rawSource.Id)!);
        }

        void RemoveSourceIfActiveStatus()
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.RawSourcesToAdd.Any(raw => raw.Id == rawSource.Id))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToAdd = [.. EditDraft.RawSourcesToAdd .Where(raw => !raw.Id.Equals(rawSource.Id))]
                };
            }
            else  if (_rawSources.Any(raw => raw.Id == rawSource.Id))
            {
                if (EditDraft.RawSourcesToRemove.Any(raw => raw.Id == rawSource.Id))
                    return;

                if(_rawSources.Count - EditDraft.RawSourcesToRemove.Count + EditDraft.RawSourcesToAdd.Count == 1)
                    throw new InvalidOperationException("Knowledge should have at least one source");

                EditDraft = EditDraft with
                {
                    RawSourcesToRemove = [.. EditDraft.RawSourcesToRemove, rawSource]
                };
            }
        }
    }

    // Completed
    public void AddContent(string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        switch (Status)
        {
            case KnowledgeStatus.Active:
                AddContentActive();
                break;
            case KnowledgeStatus.Draft:
                AddContentDraftStatus();
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void AddContentDraftStatus()
        {
            if (_content.Contains(content))
                return;

            _content.Add(content);
        }

        void AddContentActive()
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.ContentToRemove.Contains(content))
            {
                EditDraft = EditDraft with
                {
                    ContentToRemove = [.. EditDraft.ContentToRemove.Where(rs => !rs.Equals(content))]
                };
            }
            else if(!_content.Concat(EditDraft.ContentToAdd).Contains(content))
            {
                EditDraft = EditDraft with
                {
                    ContentToAdd = [.. EditDraft.ContentToAdd, content]
                };
            }
        }
    }

    // Completed
    public void RemoveContent(string content)
    {
        ArgumentNullException.ThrowIfNull(content);

        switch (Status)
        {
            case KnowledgeStatus.Active:
                RemoveContentActiveStatus();
                break;
            case KnowledgeStatus.Draft:
                RemoveContentDraftStatus();
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void RemoveContentDraftStatus()
        {
            _content.Remove(content);
        }

        void RemoveContentActiveStatus()
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.ContentToAdd.Contains(content))
            {
                EditDraft = EditDraft with
                {
                    ContentToAdd = [.. EditDraft.ContentToAdd.Where(raw => !raw.Equals(content))]
                };
            }
            else  if (_content.Contains(content))
            {
                if (EditDraft.ContentToRemove.Contains(content))
                    return;

                if(_content.Count - EditDraft.ContentToRemove.Count + EditDraft.ContentToAdd.Count == 1)
                    throw new InvalidOperationException("Knowledge should have at least one source");

                EditDraft = EditDraft with
                {
                    ContentToRemove = [.. EditDraft.ContentToRemove, content]
                };
            }
        }
    }

    /// <summary>
    ///     Apply breaking changes.
    /// </summary>
    // Completed
    public void ApplyEditDraft()
    {
        CheckActiveStatus();

        if(EditDraft is null || EditDraft.IsEmpty())
            throw new InvalidOperationException($"No changes to apply");

        ApplyContent();
        ApplyRawSources();
        Title = EditDraft.Title ?? Title;
        CoreIdea = EditDraft.CoreIdea ?? CoreIdea;
        WhenUsefully = EditDraft.WhenUsefully ?? WhenUsefully;

        EditDraft = null;

        return;

        void ApplyRawSources()
        {
            _rawSources = [.. _rawSources, .. EditDraft!.RawSourcesToAdd];

            _rawSources =
            [
                .. _rawSources
                    .Where(raw => !EditDraft.RawSourcesToRemove
                        .Any(toRemove => toRemove.Id.Equals(raw.Id)))
            ];
        }

        void ApplyContent()
        {
            _content = [.. _content, .. EditDraft!.ContentToAdd];

            _content =
            [
                .. _content
                    .Where(content => !EditDraft.ContentToRemove.Contains(content))
            ];
        }
    }

    // Completed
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

    // Completed
    private void CheckActiveStatus()
    {
        if(Status != KnowledgeStatus.Active)
            throw new InvalidOperationException("That is not active");
    }

    // Completed
    private void CheckAvailableStatusForEdit()
    {
        if (Status is not KnowledgeStatus.Active and not KnowledgeStatus.Draft)
            throw new InvalidOperationException("Knowledge should be Active or Draft");
    }
}