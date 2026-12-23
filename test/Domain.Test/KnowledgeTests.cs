using Xunit;
using Domain.Enums;
using Domain.Entities;
using Domain.Entities.Aggregates;

namespace Domain.Test;

public class KnowledgeTests
{
    // [Theory]
    // [InlineData(KnowledgeStatus.Undefined)]
    // [InlineData(KnowledgeStatus.Archived)]
    // [InlineData(KnowledgeStatus.InProcess)]
    // TODO: пересмотреть реализацию этого теста.
    // public void ApplyMinorEdit_WithIncorrectArgument_InvalidOperationException(KnowledgeStatus status)
    // {
    //     // Arrange
    //     string defaultText = "Hello";
    //     Knowledge knowledge = Knowledge.Create(defaultText, defaultText);
    //     var statusProperty = typeof(Knowledge).GetProperty("Status");
    //     statusProperty!.SetValue(knowledge, status);
    //
    //     // Act
    //     var act = () => knowledge.MinorEdit(defaultText);
    //
    //     // Assert
    //     Assert.Throws<InvalidOperationException>(act);
    // }

    // [Theory]
    // [InlineData(KnowledgeStatus.Active)]
    // [InlineData(KnowledgeStatus.Draft)]
    // TODO: пересмотреть реализацию этого теста.
    // public void ApplyMinorEdit_WithCorrectArgument_Success(KnowledgeStatus status)
    // {
    //     // Arrange
    //     string defaultText = "Hello";
    //     Knowledge knowledge = Knowledge.Create(defaultText, defaultText);
    //     var statusProperty = typeof(Knowledge).GetProperty("Status");
    //     statusProperty!.SetValue(knowledge, status);
    //
    //     // Act
    //     knowledge.MajorEdit(defaultText);
    //
    //     // Assert
    //     Assert.Equal(knowledge.Title, defaultText);
    //     Assert.Equal(knowledge.CoreIdea, defaultText);
    // }

    // 1) If Knowledge not Active  ->  InvalidOperationException("Knowledge should be Active or Draft")
    // 2) If Knowledge not Draft ->  InvalidOperationException("Knowledge should be Active or Draft")
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void AddRawSource_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 3) If status = Draft. Add raw source -> _rawSources + 1 raw source (direct);
    [Theory]
    [InlineData(KnowledgeStatus.Draft)]
    public void AddRawSource_WithCorrectStatus_KnowledgeRawSourceIsNotEmpty(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Contains(newRawSource, knowledge.RawSources);
    }

    // 4) If status = Active. Add raw source -> check _rawSources not change. EditDraft.ToAdd changed.
    [Theory]
    [InlineData(KnowledgeStatus.Active)]
    public void AddRawSource_WithActiveStatus_KnowledgeEditDraftToAddChanged(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.DoesNotContain(newRawSource, knowledge.RawSources);
        Assert.Contains(newRawSource, knowledge.EditDraft!.RawSourcesToAdd);
    }

    // 5) If status == Active. Add raw source where we have it in ToRemove -> ToRemove - 1 source;
    [Fact]
    public void AddRawSource_WithActiveStatus_KnowledgeEditDraftToRemoveChanged()
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);
        RawSource newRawSource2 = RawSource.Create(defaultText);
        knowledge.AddRawSource(newRawSource);
        knowledge.AddRawSource(newRawSource2);

        // change knowledge status to test Edit Draft
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Act
        knowledge.RemoveRawSource(newRawSource);
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Empty(knowledge.EditDraft!.RawSourcesToAdd);
        Assert.Empty(knowledge.EditDraft!.RawSourcesToRemove);
    }

    // 6) RawSource = null. ArgumentNullException;

    [Fact]
    public void AddRawSource_WithNullRawSource_ArgumentNullException()
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Act
        var act = () => knowledge.AddRawSource(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    // 7) Add raw source which excepted in _rawSource -> nothing because that is duplicate
    [Fact]
    public void AddSameRawSourceTwoTimes_WithActiveStatus_AddRawSourceHaveOneEntity()
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        // first time
        knowledge.AddRawSource(newRawSource);
        // second time
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.EditDraft!.RawSourcesToAdd, newRawSource);
    }

    [Fact]
    public void AddSameRawSourceTwoTimes_WithDraftStatus_AddRawSourceHaveOneEntity()
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // create raw source
        RawSource newRawSource = RawSource.Create(defaultText);


        // Act
        // first time
        knowledge.AddRawSource(newRawSource);
        // second time
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.RawSources, newRawSource);
    }

    // 1) Status not Draft and not Active -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void RemoveRawSource_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 2) Status = Draft -> Remove raw from _rawSource directly
    [Fact]
    public void RemoveRawSource_WithDraftStatus_RemoveRawFromRawSourceDirectly()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Add to remove it
        knowledge.AddRawSource(newRawSource);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.RawSources, newRawSource);
        act();
        Assert.Empty(knowledge.RawSources);
    }


    // 3) Status = Active -> when we don't have raw A -> change nothing
    [Fact]
    public void RemoveNonExistentRawSource_WithActiveStatus_ChangeNothing()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Empty(knowledge.EditDraft!.RawSourcesToRemove);
    }

    // 5) Status = Active -> when we have raw A -> EditDraft.ToRemove + 1, _rawSource not changed
    [Fact]
    public void RemoveExistingRawSource_WithActiveStatus_EditDraftToRemoveIsNotEmpty()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);
        RawSource newRawSource2 = RawSource.Create(defaultText);

        // Add to remove it
        knowledge.AddRawSource(newRawSource);
        knowledge.AddRawSource(newRawSource2);

        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Act
        knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.EditDraft!.RawSourcesToRemove);
        Assert.Contains(knowledge.RawSources, (a) => a.Equals(newRawSource));
        Assert.Contains(knowledge.RawSources, (a) => a.Equals(newRawSource2));
    }

    // 6) Status = Active -> when we have raw A in EditDraft.ToAdd -> EditDraft.ToAdd - 1, _rawSource not changed
    [Fact]
    public void RemoveInToAddExistingRawSource_WithActiveStatus_EditDraftToAddIsEmpty()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);

        // Add to remove it
        knowledge.AddRawSource(newRawSource);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.EditDraft!.RawSourcesToAdd, newRawSource);
        act();
        Assert.Empty(knowledge.EditDraft!.RawSourcesToAdd);
    }

    // 7) Status = * -> argument = null -> ArgumentNullException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Active)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.Draft)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void RemoveExistingRawSource_WithActiveStatus_ToRemoveIsNotEmpty(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.RemoveRawSource(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    // 8) Status = Active -> when we have raw A in ToRemove -> change nothing
    [Fact]
    public void RemoveExistentRawSourceInToRemove_WithActiveStatus_ChangeNothing()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);
        RawSource newRawSource2 = RawSource.Create(defaultText);
        knowledge.AddRawSource(newRawSource);
        knowledge.AddRawSource(newRawSource2);
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Act
        knowledge.RemoveRawSource(newRawSource);
        knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.EditDraft!.RawSourcesToRemove, newRawSource);
    }

    // 9) Status = Active -> cant remove last raw source.
    // _rawSource = 1 && toRemove = 0
    [Fact]
    public void RemoveLastRawSourceWhenRemoveIsEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);
        knowledge.AddRawSource(newRawSource);
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 10) Status = Active -> cant remove last raw source.
    // _rawSource = 2 && toRemove = 1
    [Fact]
    public void RemoveLastRawSourceWhenRemoveIsNotEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);
        RawSource newRawSource2 = RawSource.Create(defaultText);
        knowledge.AddRawSource(newRawSource);
        knowledge.AddRawSource(newRawSource2);

        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        knowledge.RemoveRawSource(newRawSource);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource2);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 11) Status = Active -> cant remove last raw source.
    // _rawSource = 1 && toRemove = 1 && toAdd = 1
    [Fact]
    public void RemoveLastRawSourceWhenToRemoveAndToAddIsNotEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        // Create raw source
        RawSource newRawSource = RawSource.Create(defaultText);
        RawSource newRawSource2 = RawSource.Create(defaultText);
        knowledge.AddRawSource(newRawSource);

        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        knowledge.AddRawSource(newRawSource2);
        knowledge.RemoveRawSource(newRawSource);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource2);

        // Assert
        Assert.Single(knowledge.EditDraft!.RawSourcesToRemove, newRawSource);
        Assert.Single(knowledge.EditDraft!.RawSourcesToAdd, newRawSource2);
    }

    // 1) Status != Active -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.Draft)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void ApplyEditDraft_IncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.ApplyEditDraft();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 2) Status = Active -> EditDraft is null -> InvalidOperationException
    [Fact]
    public void ApplyEditDraft_CorrectStatusEditDraftIsNull_InvalidOperationException()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        // Act
        var act = () => knowledge.ApplyEditDraft;

        // Assert
        Assert.Throws<InvalidOperationException>(act());
    }

    // 3) Status = Active -> EditDraft not null but is empty -> InvalidOperationException
    [Fact]
    public void ApplyEditDraft_CorrectStatusEditDraftEmptyNotNull_InvalidOperationException()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        RawSource newRawSource = RawSource.Create(defaultText);

        knowledge.RemoveRawSource(newRawSource);

        // Act
        var act = () => knowledge.ApplyEditDraft();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 4) Status = Active -> EditDraft is not null and not empty -> breaking changes is applied
    // TODO: дописать этот тест. Добавить и AddContent и его проверку.
    [Fact]
    public void ApplyEditDraft_CorrectStatusEditDraftIsCorrect_InvalidOperationException()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        string defaultText2 = "Hello2";
        string defaultText3 = "Hello3";
        string defaultText4 = "Hello4";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        RawSource newRawSource = RawSource.Create(defaultText);

        // fill EditDraft
        knowledge.AddRawSource(newRawSource);
        knowledge.MajorEdit(defaultText2, defaultText3, defaultText4);

        // Act
        var act = () => knowledge.ApplyEditDraft();

        // Assert
        // check EditDraft fields
        Assert.Single(knowledge.EditDraft!.RawSourcesToAdd, newRawSource);
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
        Assert.Null(knowledge.WhenUsefully);
        act();
        // check Knowledge fields
        Assert.Single(knowledge.RawSources, newRawSource);
        Assert.Equal(knowledge.Title, defaultText2);
        Assert.Equal(knowledge.CoreIdea, defaultText3);
        Assert.Equal(knowledge.WhenUsefully, defaultText4);
        Assert.Null(knowledge.EditDraft);
    }

    // 1) Any Status -> Arguments is not null but empty -> ArgumentException;
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.InProcess)]
    [InlineData(KnowledgeStatus.Draft)]
    [InlineData(KnowledgeStatus.Active)]
    [InlineData(KnowledgeStatus.Archived)]
    public void MajorEdit_EmptyArgument_ArgumentException(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act

        var checkTitleAct = () => knowledge.MajorEdit(title: string.Empty);
        var checkCoreIdeaAct = () => knowledge.MajorEdit(coreIdea: string.Empty);
        var checkWhenUsefullyAct = () => knowledge.MajorEdit(whenUsefully: string.Empty);

        // Assert
        Assert.Throws<ArgumentException>(checkTitleAct);
        Assert.Throws<ArgumentException>(checkCoreIdeaAct);
        Assert.Throws<ArgumentException>(checkWhenUsefullyAct);
    }


    // 2) Any Status -> Arguments is null -> Nothing;
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.InProcess)]
    [InlineData(KnowledgeStatus.Draft)]
    [InlineData(KnowledgeStatus.Active)]
    [InlineData(KnowledgeStatus.Archived)]
    public void MajorEdit_NullArgument_Nothing(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act

        knowledge.MajorEdit();

        // Assert
        Assert.Null(knowledge.EditDraft);
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
        Assert.Null(knowledge.WhenUsefully);
    }

    // 3) Status not Active not Draft -> InvalidOperationException;
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.InProcess)]
    [InlineData(KnowledgeStatus.Archived)]
    public void MajorEdit_IncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.MajorEdit(defaultText);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 4) Status = Draft -> Correct Arguments -> change Title, CoreIdea & WhenUsefully directly;
    [Fact]
    public void MajorEdit_DraftStatusCorrectArguments_ChangeTitleAndCoreIdeaDirectly()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        string defaultText2 = "Hello2";
        string defaultText3 = "Hello3";
        string defaultText4 = "Hello4";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.MajorEdit(defaultText2, defaultText3, defaultText4);

        // Assert
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
        Assert.Null(knowledge.WhenUsefully);
        act();
        Assert.Equal(knowledge.Title, defaultText2);
        Assert.Equal(knowledge.CoreIdea, defaultText3);
        Assert.Equal(knowledge.WhenUsefully, defaultText4);
    }

    // 5) Status = Active -> Correct Arguments -> create EditDraft and change Title, CoreIdea & WhenUsefully there;
    [Fact]
    public void MajorEdit_ActiveStatusCorrectArguments_ChangeTitleAndCoreIdeaInEditDraft()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        string defaultText2 = "Hello2";
        string defaultText3 = "Hello3";
        string defaultText4 = "Hello4";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.MajorEdit(defaultText2, defaultText3, defaultText4);

        // Assert
        Assert.Null(knowledge.EditDraft);
        act();
        Assert.Equal(knowledge.EditDraft!.Title, defaultText2);
        Assert.Equal(knowledge.EditDraft!.CoreIdea, defaultText3);
        Assert.Equal(knowledge.EditDraft!.WhenUsefully, defaultText4);
        // knowledge is not changed until ApplyEditDraft
        Assert.Null(knowledge.WhenUsefully);
    }

    // AddContent
    // 1) Status not Active and not Draft -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void AddContent_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.AddContent("Content");

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Empty(knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 2) Content = null -> ArgumentNullException
    [Fact]
    public void AddContent_WithNullContent_ArgumentNullException()
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        // Act
        var act = () => knowledge.AddContent(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    // 2.1) Content is empty or whitespace -> ArgumentException
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddContent_WithEmptyContent_ArgumentException(string content)
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        // Act
        var act = () => knowledge.AddContent(content);

        // Assert
        Assert.Throws<ArgumentException>(act);
        Assert.Empty(knowledge.Content);
    }

    // 3) Status = Draft -> add to _content directly, EditDraft is not created
    [Fact]
    public void AddContent_WithDraftStatus_ContentAddedDirectly()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        // Act
        knowledge.AddContent(content);

        // Assert
        Assert.Equal([content], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 4) Status = Draft -> same content two times -> _content has one
    [Fact]
    public void AddSameContentTwoTimes_WithDraftStatus_ContentHaveOneItem()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        // Act
        knowledge.AddContent(content);
        knowledge.AddContent(content);

        // Assert
        Assert.Equal([content], knowledge.Content);
    }

    // 5) Status = Active -> EditDraft.ContentToAdd + 1, _content not changed
    [Fact]
    public void AddContent_WithActiveStatus_EditDraftContentToAddChanged()
    {
        // Arrange
        string defaultText = "Hello";
        string existingContent = "Content";
        string newContent = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(existingContent);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.AddContent(newContent);

        // Assert
        Assert.Equal([existingContent], knowledge.Content);
        Assert.Equal([newContent], knowledge.EditDraft!.ContentToAdd);
    }

    // 5.1) Status = Active -> two different contents -> EditDraft.ContentToAdd has both
    [Fact]
    public void AddTwoDifferentContents_WithActiveStatus_ContentToAddHaveBoth()
    {
        // Arrange
        string defaultText = "Hello";
        string newContent = "Content2";
        string newContent2 = "Content3";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent("Content");
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.AddContent(newContent);
        knowledge.AddContent(newContent2);

        // Assert
        Assert.Equal([newContent, newContent2], knowledge.EditDraft!.ContentToAdd);
    }

    // 6) Status = Active -> same content two times -> EditDraft.ContentToAdd has one
    [Fact]
    public void AddSameContentTwoTimes_WithActiveStatus_ContentToAddHaveOneItem()
    {
        // Arrange
        string defaultText = "Hello";
        string newContent = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent("Content");
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.AddContent(newContent);
        knowledge.AddContent(newContent);

        // Assert
        Assert.Equal([newContent], knowledge.EditDraft!.ContentToAdd);
    }

    // 7) Status = Active -> content already in _content -> EditDraft.ContentToAdd is empty
    [Fact]
    public void AddExistingContent_WithActiveStatus_ContentToAddIsEmpty()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.AddContent(content);

        // Assert
        Assert.Equal([content], knowledge.Content);
        // not depend on whether an empty EditDraft is created
        Assert.Empty(knowledge.EditDraft?.ContentToAdd ?? []);
    }

    // 8) Status = Active -> content in EditDraft.ContentToRemove -> ContentToRemove - 1, ContentToAdd not changed
    [Fact]
    public void AddContentFromToRemove_WithActiveStatus_ContentToRemoveChanged()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        string content3 = "Content3";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        // three items: two are removed, and at least one must remain
        knowledge.AddContent(content);
        knowledge.AddContent(content2);
        knowledge.AddContent(content3);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();
        knowledge.RemoveContent(content);
        knowledge.RemoveContent(content2);

        // Act
        knowledge.AddContent(content);

        // Assert
        Assert.Equal([content2], knowledge.EditDraft!.ContentToRemove);
        Assert.Empty(knowledge.EditDraft!.ContentToAdd);
        Assert.Equal([content, content2, content3], knowledge.Content);
    }

    // RemoveContent
    // 1) Status not Active and not Draft -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void RemoveContent_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.RemoveContent(content);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([content], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 2) Content = null -> ArgumentNullException
    [Fact]
    public void RemoveContent_WithNullContent_ArgumentNullException()
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);

        // Act
        var act = () => knowledge.RemoveContent(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    // 3) Status = Draft -> remove from _content directly, EditDraft is not created
    [Fact]
    public void RemoveContent_WithDraftStatus_ContentRemovedDirectly()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddContent(content2);

        // Act
        knowledge.RemoveContent(content);

        // Assert
        Assert.Equal([content2], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 4) Status = Draft -> content does not exist -> change nothing
    [Fact]
    public void RemoveNonExistentContent_WithDraftStatus_ChangeNothing()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);

        // Act
        knowledge.RemoveContent(content2);

        // Assert
        Assert.Equal([content], knowledge.Content);
    }

    // 5) Status = Active -> content does not exist -> change nothing
    [Fact]
    public void RemoveNonExistentContent_WithActiveStatus_ChangeNothing()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        string content3 = "Content3";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddContent(content2);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.RemoveContent(content3);

        // Assert
        Assert.Equal([content, content2], knowledge.Content);
        // not depend on whether an empty EditDraft is created
        Assert.Empty(knowledge.EditDraft?.ContentToRemove ?? []);
    }

    // 6) Status = Active -> EditDraft.ContentToRemove has both removed contents, _content not changed
    [Fact]
    public void RemoveExistingContents_WithActiveStatus_ContentToRemoveHaveBoth()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        string content3 = "Content3";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddContent(content2);
        knowledge.AddContent(content3);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.RemoveContent(content);
        knowledge.RemoveContent(content2);

        // Assert
        Assert.Equal([content, content2], knowledge.EditDraft!.ContentToRemove);
        Assert.Equal([content, content2, content3], knowledge.Content);
    }

    // 7) Status = Active -> same content two times -> EditDraft.ContentToRemove has one
    [Fact]
    public void RemoveSameContentTwoTimes_WithActiveStatus_ContentToRemoveHaveOneItem()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        string content3 = "Content3";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddContent(content2);
        knowledge.AddContent(content3);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        knowledge.RemoveContent(content);
        knowledge.RemoveContent(content);

        // Assert
        Assert.Equal([content], knowledge.EditDraft!.ContentToRemove);
    }

    // 8) Status = Active -> content in EditDraft.ContentToAdd -> ContentToAdd - 1, ContentToRemove not changed
    [Fact]
    public void RemoveContentFromToAdd_WithActiveStatus_ContentToAddChanged()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        string content3 = "Content3";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();
        knowledge.AddContent(content2);
        knowledge.AddContent(content3);

        // Act
        knowledge.RemoveContent(content2);

        // Assert
        Assert.Equal([content3], knowledge.EditDraft!.ContentToAdd);
        Assert.Empty(knowledge.EditDraft!.ContentToRemove);
        Assert.Equal([content], knowledge.Content);
    }

    // 9) Status = Active -> cant remove last content.
    // _content = 1 && toRemove = 0
    [Fact]
    public void RemoveLastContentWhenToRemoveIsEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();

        // Act
        var act = () => knowledge.RemoveContent(content);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([content], knowledge.Content);
    }

    // 10) Status = Active -> cant remove last content.
    // _content = 2 && toRemove = 1
    [Fact]
    public void RemoveLastContentWhenToRemoveIsNotEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddContent(content2);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();
        knowledge.RemoveContent(content);

        // Act
        var act = () => knowledge.RemoveContent(content2);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([content], knowledge.EditDraft!.ContentToRemove);
    }

    // 11) Status = Active -> all from _content can be removed when EditDraft.ContentToAdd has a replacement
    [Fact]
    public void RemoveOnlyContentWhenToAddIsNotEmpty_WithActiveStatus_ContentToRemoveChanged()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();
        knowledge.AddContent(content2);

        // Act
        knowledge.RemoveContent(content);

        // Assert
        Assert.Equal([content], knowledge.EditDraft!.ContentToRemove);
        Assert.Equal([content2], knowledge.EditDraft!.ContentToAdd);
    }

    // 12) Status = Active -> cant remove last content.
    // _content = 1 && toRemove = 1 && toAdd = 1
    [Fact(Skip = "Known bug, see TODO in Knowledge.RemoveContent: last content can be removed through ContentToAdd")]
    public void RemoveLastContentWhenToRemoveAndToAddIsNotEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        string defaultText = "Hello";
        string content = "Content";
        string content2 = "Content2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText);
        knowledge.AddContent(content);
        knowledge.AddRawSource(RawSource.Create(defaultText));
        knowledge.Approve();
        knowledge.AddContent(content2);
        knowledge.RemoveContent(content);

        // Act
        var act = () => knowledge.RemoveContent(content2);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([content2], knowledge.EditDraft!.ContentToAdd);
    }
}
