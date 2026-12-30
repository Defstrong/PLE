using Domain.Enums;
using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

public class ApplyEditDraftTests
{
    // 1) Status != Active -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.Draft)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void ApplyEditDraft_IncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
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
        Knowledge knowledge = KnowledgeFactory.CreateActive();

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
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        RawSource newRawSource = RawSource.Create("New raw source");

        knowledge.RemoveRawSource(newRawSource);

        // Act
        var act = () => knowledge.ApplyEditDraft();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 4) Status = Active -> EditDraft is not null and not empty -> breaking changes is applied
    [Fact]
    public void ApplyEditDraft_WhenDraftHasChanges_AppliesChangesAndClosesDraft()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive(content: "Old content");
        RawSource oldRawSource = knowledge.RawSources.Single();
        RawSource newRawSource = RawSource.Create("New raw source");

        knowledge.MajorEdit("New title", "New core idea", "New when usefully");
        knowledge.AddContent("New content");
        knowledge.AddRawSource(newRawSource);

        // Act
        knowledge.ApplyEditDraft();

        // Assert
        Assert.Equal("New title", knowledge.Title);
        Assert.Equal("New core idea", knowledge.CoreIdea);
        Assert.Equal("New when usefully", knowledge.WhenUsefully);
        Assert.Equal(["Old content", "New content"], knowledge.Content);
        Assert.Equal([oldRawSource, newRawSource], knowledge.RawSources);
        Assert.Null(knowledge.EditDraft);
    }
}
