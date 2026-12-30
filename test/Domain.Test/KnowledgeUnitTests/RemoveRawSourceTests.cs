using Domain.Enums;
using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

public class RemoveRawSourceTests
{
    // 1) Status not Draft and not Active -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void RemoveRawSource_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create("New raw source");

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        // the only raw source from factory
        RawSource newRawSource = knowledge.RawSources.Single();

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
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        RawSource newRawSource = RawSource.Create("New raw source");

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        // the only raw source from factory
        RawSource newRawSource = knowledge.RawSources.Single();
        RawSource newRawSource2 = RawSource.Create("Another raw source");

        // Add to remove it
        knowledge.AddRawSource(newRawSource2);

        knowledge.Approve();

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
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        RawSource newRawSource = RawSource.Create("New raw source");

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
    public void RemoveRawSource_WithNullRawSource_ArgumentNullException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        // the only raw source from factory
        RawSource newRawSource = knowledge.RawSources.Single();
        RawSource newRawSource2 = RawSource.Create("Another raw source");
        knowledge.AddRawSource(newRawSource2);
        knowledge.Approve();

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
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        // the only raw source from factory
        RawSource newRawSource = knowledge.RawSources.Single();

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        // the only raw source from factory
        RawSource newRawSource = knowledge.RawSources.Single();
        RawSource newRawSource2 = RawSource.Create("Another raw source");
        knowledge.AddRawSource(newRawSource2);

        knowledge.Approve();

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
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        // the only raw source from factory
        RawSource newRawSource = knowledge.RawSources.Single();
        RawSource newRawSource2 = RawSource.Create("Another raw source");

        knowledge.AddRawSource(newRawSource2);
        knowledge.RemoveRawSource(newRawSource);

        // Act
        var act = () => knowledge.RemoveRawSource(newRawSource2);

        // Assert
        Assert.Single(knowledge.EditDraft!.RawSourcesToRemove, newRawSource);
        Assert.Single(knowledge.EditDraft!.RawSourcesToAdd, newRawSource2);
    }
}
