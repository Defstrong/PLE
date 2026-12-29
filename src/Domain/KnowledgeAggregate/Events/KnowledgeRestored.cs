using Domain.Common;

namespace Domain.KnowledgeAggregate.Events;

public record KnowledgeRestored(Guid KnowledgeId) : IDomainEvent;