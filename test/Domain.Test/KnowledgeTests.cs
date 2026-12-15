using Xunit;
using Domain.Entities.Aggregates;
using Domain.Enums;

namespace Domain.Test;

public class KnowledgeTests
{
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void ApplyMirorEdit_WithIncorrectArgument_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(defaultText, defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty("Status");
        statusProperty!.SetValue(knowledge, status);
        
        // Act
        var act = () => knowledge.MinorEdit(defaultText);
        
        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
    
    [Theory]
    [InlineData(KnowledgeStatus.Active)]
    [InlineData(KnowledgeStatus.Draft)]
    public void ApplyMirrorEdit_WithCorrectArgument_Success(KnowledgeStatus status)
    {
        // Arrange
        string defaultText = "Hello";
        Knowledge knowledge = Knowledge.Create(defaultText, defaultText, new());
        var statusProperty = typeof(Knowledge).GetProperty("Status");
        statusProperty!.SetValue(knowledge, status);
        
        // Act
        knowledge.MinorEdit(defaultText);
        
        // Assert
        Assert.Equal(knowledge.Title, defaultText);
        Assert.Equal(knowledge.CoreIdea, defaultText);
    }
}