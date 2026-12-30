using Domain.Enums;
using Domain.KnowledgeAggregate;
using Domain.KnowledgeAggregate.Events;

namespace Domain.Test.KnowledgeUnitTests;

public class RestoreTests
{
    // 1) Status archive -> restore -> status = active,
    // DomainEvents have single KnowledgeRestored
    [Fact]
    public void Restore_CorrectProperties_KnowledgeRestoredEventAdded()
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        knowledge.Archived();
        KnowledgeRestored restoredEvent = RestoreEvent(knowledge.Id);

        var act = () => knowledge.Restore();

        Assert.Equal(KnowledgeStatus.Archived, knowledge.Status);
        act();
        Assert.Equal(KnowledgeStatus.Active, knowledge.Status);
        Assert.Equal(restoredEvent, knowledge.DomainEvents.OfType<KnowledgeRestored>().Single());
    }

    // 2) Status != Archive -> InvalidOperationException
    [Theory]
    [InlineData(KnowledgeStatus.Active)]
    [InlineData(KnowledgeStatus.Draft)]
    [InlineData(KnowledgeStatus.InProcess)]
    [InlineData(KnowledgeStatus.Undefined)]
    public void Restore_IncorrectStatus_InvalidOperationException(KnowledgeStatus status)
    {
        // Arrange
        Knowledge knowledge = KnowledgeFactory.CreateActive();
        var statusProperty = typeof(Knowledge).GetProperty("Status");
        statusProperty!.SetValue(knowledge, status);

        var act = () => knowledge.Restore();

        Assert.Throws<InvalidOperationException>(act);
    }

    private static KnowledgeRestored RestoreEvent(Guid knowledgeId)
        => new KnowledgeRestored(knowledgeId);
}
