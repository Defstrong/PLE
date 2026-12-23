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
    //     Knowledge knowledge = Knowledge.Create(defaultText, defaultText, new());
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
    //     Knowledge knowledge = Knowledge.Create(defaultText, defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());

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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        RawSource newRawSource = RawSource.Create(defaultText);

        // fill EditDraft
        knowledge.AddRawSource(newRawSource);
        knowledge.MajorEdit(defaultText2, defaultText2);

        // Act
        var act = () => knowledge.ApplyEditDraft();

        // Assert
        // check EditDraft fields
        Assert.Single(knowledge.EditDraft!.RawSourcesToAdd, newRawSource);
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
        act();
        // check Knowledge fields
        Assert.Single(knowledge.RawSources, newRawSource);
        Assert.Equal(knowledge.Title, defaultText2);
        Assert.Equal(knowledge.CoreIdea, defaultText2);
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act

        var checkTitleAct = () => knowledge.MajorEdit(title: string.Empty);
        var checkCoreIdeaAct = () => knowledge.MajorEdit(coreIdea: string.Empty);

        // Assert
        Assert.Throws<ArgumentException>(checkTitleAct);
        Assert.Throws<ArgumentException>(checkCoreIdeaAct);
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act

        knowledge.MajorEdit();

        // Assert
        Assert.Null(knowledge.EditDraft);
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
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
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.MajorEdit(defaultText);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 4) Status = Draft -> Correct Arguments -> change Title & CoreIdea directly;
    [Fact]
    public void MajorEdit_DraftStatusCorrectArguments_ChangeTitleAndCoreIdeaDirectly()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        string defaultText2 = "Hello2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.MajorEdit(defaultText2, defaultText2);

        // Assert
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
        act();
        Assert.Equal(knowledge.Title, defaultText2);
        Assert.Equal(knowledge.CoreIdea, defaultText2);
    }

    // 5) Status = Active -> Correct Arguments -> create EditDraft and change Title & CoreIdea there;
    [Fact]
    public void MajorEdit_ActiveStatusCorrectArguments_ChangeTitleAndCoreIdeaInEditDraft()
    {
        // Arrange
        // Create Knowledge
        string defaultText = "Hello";
        string defaultText2 = "Hello2";
        string defaultText3 = "Hello2";
        Knowledge knowledge = Knowledge.Create(title: defaultText, coreIdea: defaultText, new());

        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, KnowledgeStatus.Active);

        RawSource newRawSource = RawSource.Create(defaultText);

        // Act
        var act = () => knowledge.MajorEdit(defaultText2, defaultText3);

        // Assert
        Assert.Null(knowledge.EditDraft);
        act();
        Assert.Equal(knowledge.EditDraft!.Title, defaultText2);
        Assert.Equal(knowledge.EditDraft!.CoreIdea, defaultText3);
    }
}