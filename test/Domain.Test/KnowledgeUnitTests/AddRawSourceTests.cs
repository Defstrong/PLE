using Domain.Enums;
using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

public class AddRawSourceTests
{
    // 1) If Knowledge not Active  ->  InvalidOperationException("Knowledge should be Active or Draft")
    // 2) If Knowledge not Draft ->  InvalidOperationException("Knowledge should be Active or Draft")
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void AddRawSource_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        RawSource newRawSource = RawSource.Create("New raw source");

        // Act
        var act = () => knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 3) If status = Draft. Add raw source -> _rawSources + 1 raw source (direct);
    [Fact]
    public void AddRawSource_WithCorrectStatus_KnowledgeRawSourceIsNotEmpty()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        RawSource newRawSource = RawSource.Create("New raw source");

        // Act
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Contains(newRawSource, knowledge.RawSources);
    }

    // 4) If status = Active. Add raw source -> check _rawSources not change. EditDraft.ToAdd changed.
    [Fact]
    public void AddRawSource_WithActiveStatus_KnowledgeEditDraftToAddChanged()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        RawSource newRawSource = RawSource.Create("New raw source");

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        RawSource newRawSource = RawSource.Create("New raw source");
        knowledge.AddRawSource(newRawSource);

        // change knowledge status to test Edit Draft
        knowledge.Approve();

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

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
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        RawSource newRawSource = RawSource.Create("New raw source");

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        RawSource newRawSource = RawSource.Create("New raw source");

        // Act
        // first time
        knowledge.AddRawSource(newRawSource);
        // second time
        knowledge.AddRawSource(newRawSource);

        // Assert
        Assert.Single(knowledge.RawSources, newRawSource);
    }
}
