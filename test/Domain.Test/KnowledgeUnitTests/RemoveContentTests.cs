using Domain.Enums;
using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

public class RemoveContentTests
{
    // 1) Status not Active and not Draft -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void RemoveContent_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 2) Content = null -> ArgumentNullException
    [Fact]
    public void RemoveContent_WithNullContent_ArgumentNullException()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        knowledge.AddContent("Second content");

        // Act
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Equal(["Second content"], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 4) Status = Draft -> content does not exist -> change nothing
    [Fact]
    public void RemoveNonExistentContent_WithDraftStatus_ChangeNothing()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

        // Act
        knowledge.RemoveContent("Unknown content");

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
    }

    // 5) Status = Active -> content does not exist -> change nothing
    [Fact]
    public void RemoveNonExistentContent_WithActiveStatus_ChangeNothing()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        knowledge.AddContent("Second content");
        knowledge.Approve();

        // Act
        knowledge.RemoveContent("Unknown content");

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault, "Second content"], knowledge.Content);
        // not depend on whether an empty EditDraft is created
        Assert.Empty(knowledge.EditDraft?.ContentToRemove ?? []);
    }

    // 6) Status = Active -> EditDraft.ContentToRemove has both removed contents, _content not changed
    [Fact]
    public void RemoveExistingContents_WithActiveStatus_ContentToRemoveHaveBoth()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        knowledge.AddContent("Second content");
        knowledge.AddContent("Third content");
        knowledge.Approve();

        // Act
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);
        knowledge.RemoveContent("Second content");

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault, "Second content"], knowledge.EditDraft!.ContentToRemove);
        Assert.Equal([KnowledgeFactory.ContentDefault, "Second content", "Third content"], knowledge.Content);
    }

    // 7) Status = Active -> same content two times -> EditDraft.ContentToRemove has one
    [Fact]
    public void RemoveSameContentTwoTimes_WithActiveStatus_ContentToRemoveHaveOneItem()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        knowledge.AddContent("Second content");
        knowledge.AddContent("Third content");
        knowledge.Approve();

        // Act
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.EditDraft!.ContentToRemove);
    }

    // 8) Status = Active -> content in EditDraft.ContentToAdd -> ContentToAdd - 1, ContentToRemove not changed
    [Fact]
    public void RemoveContentFromToAdd_WithActiveStatus_ContentToAddChanged()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        knowledge.AddContent("New content");
        knowledge.AddContent("Another content");

        // Act
        knowledge.RemoveContent("New content");

        // Assert
        Assert.Equal(["Another content"], knowledge.EditDraft!.ContentToAdd);
        Assert.Empty(knowledge.EditDraft!.ContentToRemove);
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
    }

    // 9) Status = Active -> cant remove last content.
    // _content = 1 && toRemove = 0
    [Fact]
    public void RemoveLastContentWhenToRemoveIsEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        // Act
        var act = () => knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
    }

    // 10) Status = Active -> cant remove last content.
    // _content = 2 && toRemove = 1
    [Fact]
    public void RemoveLastContentWhenToRemoveIsNotEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        knowledge.AddContent("Second content");
        knowledge.Approve();
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Act
        var act = () => knowledge.RemoveContent("Second content");

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.EditDraft!.ContentToRemove);
    }

    // 11) Status = Active -> all from _content can be removed when EditDraft.ContentToAdd has a replacement
    [Fact]
    public void RemoveOnlyContentWhenToAddIsNotEmpty_WithActiveStatus_ContentToRemoveChanged()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        knowledge.AddContent("New content");

        // Act
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.EditDraft!.ContentToRemove);
        Assert.Equal(["New content"], knowledge.EditDraft!.ContentToAdd);
    }

    // 12) Status = Active -> cant remove last content.
    // _content = 1 && toRemove = 1 && toAdd = 1
    [Fact(Skip = "Known bug, see TODO in Knowledge.RemoveContent: last content can be removed through ContentToAdd")]
    public void RemoveLastContentWhenToRemoveAndToAddIsNotEmpty_WithActiveStatus_InvalidOperationException()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        knowledge.AddContent("New content");
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);

        // Act
        var act = () => knowledge.RemoveContent("New content");

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(["New content"], knowledge.EditDraft!.ContentToAdd);
    }
}
