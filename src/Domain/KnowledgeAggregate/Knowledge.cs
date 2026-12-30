using Domain.Enums;
using Domain.Common;
using Domain.KnowledgeAggregate.Events;

namespace Domain.KnowledgeAggregate;

public sealed class Knowledge : AggregateRoot
{
    private List<string> _content = [];
    private List<RawSource> _rawSources = [];

    /// <summary>
    ///     Creates knowledge in the Draft status. Arguments are validated in <see cref="Create"/>.
    /// </summary>
    /// <param name="title">Title of the knowledge.</param>
    /// <param name="coreIdea">Core idea of the knowledge.</param>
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
    public IReadOnlyCollection<string> Content => _content.AsReadOnly();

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
    public IReadOnlyCollection<RawSource> RawSources => _rawSources.AsReadOnly();

    private Knowledge() {}

    /// <summary>
    ///     Creates new knowledge in the Draft status.
    /// </summary>
    /// <remarks>
    ///     Content and raw sources are empty after creation: use <see cref="AddContent"/>
    ///     and <see cref="AddRawSource"/> to fill them.
    /// </remarks>
    /// <param name="title">Title, must not be empty.</param>
    /// <param name="coreIdea">Core idea, must not be empty.</param>
    /// <returns>New knowledge in the Draft status.</returns>
    /// <exception cref="ArgumentNullException">Any argument is null.</exception>
    /// <exception cref="ArgumentException">Title or core idea is empty or whitespace.</exception>
    public static Knowledge Create(string title, string coreIdea)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(coreIdea);

        return new Knowledge(title, coreIdea);
    }

    /// <summary>
    ///     Changes <see cref="Title"/>, <see cref="CoreIdea"/> and/or <see cref="WhenUsefully"/>.
    /// </summary>
    /// <remarks>
    ///     Draft: changes the knowledge directly.<br/>
    ///     Active: writes changes to <see cref="EditDraft"/>, the knowledge stays the same
    ///     until <see cref="ApplyEditDraft"/>.<br/>
    ///     If all arguments are null, does nothing in any status.
    /// </remarks>
    /// <param name="title">New title, or null to keep the current one.</param>
    /// <param name="coreIdea">New core idea, or null to keep the current one.</param>
    /// <param name="whenUsefully">New description of when the knowledge is useful, or null to keep the current one.</param>
    /// <exception cref="ArgumentException">Any passed argument is empty or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Status is neither Active nor Draft.</exception>
    // Completed
    public void MajorEdit(string? title = null, string? coreIdea = null, string? whenUsefully = null)
    {
        if (title == null && coreIdea == null && whenUsefully == null)
            return;

        if(title?.Trim().Length == 0)
            throw new ArgumentException("Title must not be empty or should be null");
        if(coreIdea?.Trim().Length == 0)
            throw new ArgumentException("CoreIdea must not be empty or should be null");
        if(whenUsefully?.Trim().Length == 0)
            throw new ArgumentException("WhenUsefully must not be empty or should be null");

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
                WhenUsefully =  whenUsefully ?? EditDraft.WhenUsefully
            };
        }

        void WhenDraftStatus()
        {
            Title = title ?? Title;
            CoreIdea = coreIdea ?? CoreIdea;
            WhenUsefully = whenUsefully ?? WhenUsefully;
        }
    }

    /// <summary>
    ///     Moves the knowledge from Active to Archived.
    /// </summary>
    /// <remarks>
    ///     An open <see cref="EditDraft"/> is kept and is available again after <see cref="Restore"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Status is not Active.</exception>
    // Completed
    public void Archived()
    {
        CheckActiveStatus();

        Status = KnowledgeStatus.Archived;

        Raise(new KnowledgeArchived(Id));
    }

    /// <summary>
    ///     Returns the knowledge from Archived to Active.
    /// </summary>
    /// <remarks>
    ///     An <see cref="EditDraft"/> that was open before archiving is still open.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Status is not Archived.</exception>
    // Completed
    public void Restore()
    {
        if (Status != KnowledgeStatus.Archived)
            throw new InvalidOperationException("That is not archived");

        Status = KnowledgeStatus.Active;

        Raise(new KnowledgeRestored(Id));
    }


    /// <summary>
    ///     Adds a raw source. Sources are compared by Id.
    /// </summary>
    // TODO: Add tests and XML comments;
    public void AddRawSource(in IReadOnlyCollection<RawSource> rawSources)
    {
        foreach (var rawSource in rawSources)
        {
            AddRawSource(rawSource);
        }
    }

    /// <summary>
    ///     Adds a raw source. Sources are compared by Id.
    /// </summary>
    /// <remarks>
    ///     Draft: adds to <see cref="RawSources"/> directly, a duplicate is ignored.<br/>
    ///     Active: changes only <see cref="EditDraft"/>. A source marked for removal is unmarked,
    ///     a source that already exists is ignored, any other is added to the draft.
    /// </remarks>
    /// <param name="rawSource">Raw source to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="rawSource"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Status is neither Active nor Draft.</exception>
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

    /// <summary>
    ///     Removes a raw source. Sources are compared by Id, an unknown source is ignored.
    /// </summary>
    /// <remarks>
    ///     Draft: removes from <see cref="RawSources"/> directly, the last source can be removed too.<br/>
    ///     Active: changes only <see cref="EditDraft"/>. A source added in the draft is dropped from it,
    ///     a source of the knowledge is marked for removal.
    /// </remarks>
    /// <param name="rawSource">Raw source to remove.</param>
    /// <exception cref="ArgumentNullException"><paramref name="rawSource"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Status is neither Active nor Draft, or in Active the source to mark is the last one left.</exception>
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

            // TODO: здесь нет проверки "минимум один источник". Knowledge [A]: Add B -> Remove A -> Remove B -> Apply -> источников 0.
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

    /// <summary>
    ///     Adds a content item. Items are compared by exact text.
    /// </summary>
    // TODO: Add tests and XML comments;
    public void AddContent(in IReadOnlyCollection<string> contents)
    {
        foreach (var content in contents)
            AddContent(content);
    }

    /// <summary>
    ///     Adds a content item. Items are compared by exact text.
    /// </summary>
    /// <remarks>
    ///     Draft: adds to <see cref="Content"/> directly, a duplicate is ignored.<br/>
    ///     Active: changes only <see cref="EditDraft"/>. An item marked for removal is unmarked,
    ///     an item that already exists is ignored, any other is added to the draft.
    /// </remarks>
    /// <param name="content">Text or file path, must not be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="content"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="content"/> is empty or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Status is neither Active nor Draft.</exception>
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

    /// <summary>
    ///     Removes a content item. Items are compared by exact text, an unknown item is ignored.
    /// </summary>
    /// <remarks>
    ///     Draft: removes from <see cref="Content"/> directly, the last item can be removed too.<br/>
    ///     Active: changes only <see cref="EditDraft"/>. An item added in the draft is dropped from it,
    ///     an item of the knowledge is marked for removal.
    /// </remarks>
    /// <param name="content">Content item to remove.</param>
    /// <exception cref="ArgumentNullException"><paramref name="content"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Status is neither Active nor Draft, or in Active the item to mark is the last one left.</exception>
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

            // TODO: здесь нет проверки "минимум один контент". Knowledge [A]: Add B -> Remove A -> Remove B -> Apply -> контента 0.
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

                // TODO: в тексте исключения ниже "source", а речь о контенте.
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
    ///     Applies all changes from <see cref="EditDraft"/> to the knowledge and closes the draft.
    /// </summary>
    /// <remarks>
    ///     Null fields of the draft mean "not changed", so the current values are kept.<br/>
    ///     For content and raw sources additions are applied first, then removals.<br/>
    ///     After success <see cref="EditDraft"/> is null.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Status is not Active, or the draft is missing or empty.</exception>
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

        Raise(new KnowledgeEdited(Id));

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

    /// <summary>
    ///     Discards all changes from <see cref="EditDraft"/>, the knowledge stays the same.
    /// </summary>
    /// <remarks>
    ///     Does nothing if there is no open draft.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Status is not Active.</exception>
    // TODO: дополнить логику.
    public void CancelEditDraft()
    {
        CheckActiveStatus();

        EditDraft = null;
    }

    /// <summary>
    ///     Approves the knowledge: moves it from Draft to Active.
    /// </summary>
    /// <remarks>
    ///     After approval changes go only through <see cref="EditDraft"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Status is not Draft, or title, core idea, content or raw sources are empty.</exception>
    // Completed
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
        if(RawSources?.Count == 0)
            throw new InvalidOperationException($"{nameof(RawSources)} must not be empty");

        Status = KnowledgeStatus.Active;

        Raise(new KnowledgeApproved(Id));
    }

    /// <summary>
    ///     Checks that the knowledge is Active.
    /// </summary>
    /// <exception cref="InvalidOperationException">Status is not Active.</exception>
    // Completed
    private void CheckActiveStatus()
    {
        if(Status != KnowledgeStatus.Active)
            throw new InvalidOperationException("That is not active");
    }

    // Completed
    // private void CheckAvailableStatusForEdit()
    // {
    //     if (Status is not KnowledgeStatus.Active and not KnowledgeStatus.Draft)
    //         throw new InvalidOperationException("Knowledge should be Active or Draft");
    // }
}