using Domain.Enums;
using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

public class AddContentTests
{
    // 1) Status not Active and not Draft -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void AddContent_WithIncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.AddContent("Content");

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 2) Content = null -> ArgumentNullException
    [Fact]
    public void AddContent_WithNullContent_ArgumentNullException()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

        // Act
        var act = () => knowledge.AddContent(content);

        // Assert
        Assert.Throws<ArgumentException>(act);
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
    }

    // 3) Status = Draft -> add to _content directly, EditDraft is not created
    [Fact]
    public void AddContent_WithDraftStatus_ContentAddedDirectly()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

        // Act
        knowledge.AddContent("New content");

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault, "New content"], knowledge.Content);
        Assert.Null(knowledge.EditDraft);
    }

    // 4) Status = Draft -> same content two times -> _content has one
    [Fact]
    public void AddSameContentTwoTimes_WithDraftStatus_ContentHaveOneItem()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

        // Act
        knowledge.AddContent("New content");
        knowledge.AddContent("New content");

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault, "New content"], knowledge.Content);
    }

    // 5) Status = Active -> EditDraft.ContentToAdd + 1, _content not changed
    [Fact]
    public void AddContent_WithActiveStatus_EditDraftContentToAddChanged()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        // Act
        knowledge.AddContent("New content");

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
        Assert.Equal(["New content"], knowledge.EditDraft!.ContentToAdd);
    }

    // 5.1) Status = Active -> two different contents -> EditDraft.ContentToAdd has both
    [Fact]
    public void AddTwoDifferentContents_WithActiveStatus_ContentToAddHaveBoth()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        // Act
        knowledge.AddContent("New content");
        knowledge.AddContent("Another content");

        // Assert
        Assert.Equal(["New content", "Another content"], knowledge.EditDraft!.ContentToAdd);
    }

    // 6) Status = Active -> same content two times -> EditDraft.ContentToAdd has one
    [Fact]
    public void AddSameContentTwoTimes_WithActiveStatus_ContentToAddHaveOneItem()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        // Act
        knowledge.AddContent("New content");
        knowledge.AddContent("New content");

        // Assert
        Assert.Equal(["New content"], knowledge.EditDraft!.ContentToAdd);
    }

    // 7) Status = Active -> content already in _content -> EditDraft.ContentToAdd is empty
    [Fact]
    public void AddExistingContent_WithActiveStatus_ContentToAddIsEmpty()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        // Act
        knowledge.AddContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Equal([KnowledgeFactory.ContentDefault], knowledge.Content);
        // not depend on whether an empty EditDraft is created
        Assert.Empty(knowledge.EditDraft?.ContentToAdd ?? []);
    }

    // 8) Status = Active -> content in EditDraft.ContentToRemove -> ContentToRemove - 1, ContentToAdd not changed
    [Fact]
    public void AddContentFromToRemove_WithActiveStatus_ContentToRemoveChanged()
    {
        // Arrange
        // three items: two are removed, and at least one must remain
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        knowledge.AddContent("Second content");
        knowledge.AddContent("Third content");
        knowledge.Approve();
        knowledge.RemoveContent(KnowledgeFactory.ContentDefault);
        knowledge.RemoveContent("Second content");

        // Act
        knowledge.AddContent(KnowledgeFactory.ContentDefault);

        // Assert
        Assert.Equal(["Second content"], knowledge.EditDraft!.ContentToRemove);
        Assert.Empty(knowledge.EditDraft!.ContentToAdd);
        Assert.Equal([KnowledgeFactory.ContentDefault, "Second content", "Third content"], knowledge.Content);
    }
}
