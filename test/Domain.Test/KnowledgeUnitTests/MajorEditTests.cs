using Domain.Enums;
using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

public class MajorEditTests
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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        knowledge.MajorEdit();

        // Assert
        Assert.Null(knowledge.EditDraft);
        Assert.Equal(KnowledgeFactory.TitleDefault, knowledge.Title);
        Assert.Equal(KnowledgeFactory.CoreIdeaDefault, knowledge.CoreIdea);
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
        Knowledge knowledge = KnowledgeFactory.CreateDraft();
        var statusProperty = typeof(Knowledge).GetProperty($"{nameof(Knowledge.Status)}");
        statusProperty!.SetValue(knowledge, status);

        // Act
        var act = () => knowledge.MajorEdit("New title");

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // 4) Status = Draft -> Correct Arguments -> change Title, CoreIdea & WhenUsefully directly;
    [Fact]
    public void MajorEdit_DraftStatusCorrectArguments_ChangeTitleAndCoreIdeaDirectly()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateDraft();

        // Act
        knowledge.MajorEdit("New title", "New core idea", "New when usefully");

        // Assert
        Assert.Equal("New title", knowledge.Title);
        Assert.Equal("New core idea", knowledge.CoreIdea);
        Assert.Equal("New when usefully", knowledge.WhenUsefully);
    }

    // 5) Status = Active -> Correct Arguments -> create EditDraft and change Title, CoreIdea & WhenUsefully there;
    [Fact]
    public void MajorEdit_ActiveStatusCorrectArguments_ChangeTitleAndCoreIdeaInEditDraft()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();

        // Act
        knowledge.MajorEdit("New title", "New core idea", "New when usefully");

        // Assert
        Assert.Equal("New title", knowledge.EditDraft!.Title);
        Assert.Equal("New core idea", knowledge.EditDraft!.CoreIdea);
        Assert.Equal("New when usefully", knowledge.EditDraft!.WhenUsefully);
        // knowledge is not changed until ApplyEditDraft
        Assert.Equal(KnowledgeFactory.TitleDefault, knowledge.Title);
        Assert.Equal(KnowledgeFactory.CoreIdeaDefault, knowledge.CoreIdea);
        Assert.Null(knowledge.WhenUsefully);
    }
}
