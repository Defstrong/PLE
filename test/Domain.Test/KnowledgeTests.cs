using Xunit;
using Domain.Enums;
using Domain.Entities;
using Domain.Entities.Aggregates;

namespace Domain.Test;

public class KnowledgeTests
{
    [Theory]
    [InlineData(KnowledgeStatus.Undefined)]
    [InlineData(KnowledgeStatus.Archived)]
    [InlineData(KnowledgeStatus.InProcess)]
    public void ApplyMinorEdit_WithIncorrectArgument_InvalidOperationException(KnowledgeStatus status)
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
    public void ApplyMinorEdit_WithCorrectArgument_Success(KnowledgeStatus status)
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
        knowledge.AddRawSource(newRawSource);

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
}