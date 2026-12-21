using Domain.Enums;

namespace Domain.Entities.Aggregates;

// TODO: Написать метод для AddContent, RemoveContent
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
    public IReadOnlyCollection<string> Content
    {
        get => _content;
        private set => _content = [ .. value];
    }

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
    public IReadOnlyCollection<RawSource> RawSources
    {
        get => _rawSources;
        private set => _rawSources = [.. value];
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
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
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

    // Completed
    public void AddRawSource(RawSource rawSource)
    {
        ArgumentNullException.ThrowIfNull(rawSource);

        switch (Status)
        {
            case KnowledgeStatus.Active:
                AddRawSourceActiveStatus(rawSource);
                break;
            case KnowledgeStatus.Draft:
                AddRawSourceDraftStatus(rawSource);
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void AddRawSourceDraftStatus(RawSource source)
        {
            if (_rawSources.Any(raw => raw.Id == source.Id))
                return;

            _rawSources.Add(source);
        }

        void AddRawSourceActiveStatus(RawSource source)
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.RawSourcesToRemove.Any(raw => raw.Id == source.Id))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToRemove = [.. EditDraft.RawSourcesToRemove.Where(rs => !rs.Id.Equals(source.Id))]
                };
            }
            else if(_rawSources.Concat(EditDraft.RawSourcesToAdd).All(raw => raw.Id != source.Id))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToAdd = [.. EditDraft.RawSourcesToAdd, source]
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
                RemoveSourceIfActiveStatus(rawSource);
                break;
            case KnowledgeStatus.Draft:
                RemoveSourceIfDraftStatus(rawSource);
                break;
            default:
                throw new InvalidOperationException("Knowledge should be Active or Draft");
        }

        return;

        void RemoveSourceIfDraftStatus(RawSource source)
        {
            _rawSources.Remove(_rawSources.FirstOrDefault(raw => raw.Id == source.Id)!);
        }

        // TODO: Сделать проверку: не позволять удалить последний эелемент. At least one raw source;
        void RemoveSourceIfActiveStatus(RawSource source)
        {
            EditDraft ??= new EditDraft();

            if (EditDraft.RawSourcesToAdd.Any(raw => raw.Id == source.Id))
            {
                EditDraft = EditDraft with
                {
                    RawSourcesToAdd = [.. EditDraft.RawSourcesToAdd .Where(raw => !raw.Id.Equals(source.Id))]
                };
            }
            else  if (_rawSources.Any(raw => raw.Id == source.Id))
            {
                if (EditDraft.RawSourcesToRemove.Any(raw => raw.Id == source.Id))
                    return;

                EditDraft = EditDraft with
                {
                    RawSourcesToRemove = [.. EditDraft.RawSourcesToRemove, source]
                };
            }
        }
    }

    // TODO: подумать над реализацией и идеей
    // public void SaveEditDraft(EditDraft editDraft)
    // {
    //     CheckActiveStatus();
    //
    //     ArgumentNullException.ThrowIfNull(editDraft);
    //
    //     EditDraft = editDraft;
    // }

    /// <summary>
    ///     Apply breaking changes.
    /// </summary>

    // TODO: написать тест -> после успешного apply -> EditDraft = null
    public void ApplyEditDraft()
    {
        CheckActiveStatus();

        if(EditDraft is null)
            throw new InvalidOperationException($"No changes to apply");

        if(EditDraft.IsEmpty())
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