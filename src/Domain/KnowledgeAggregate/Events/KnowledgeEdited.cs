using Domain.Common;

namespace Domain.KnowledgeAggregate.Events;

public record KnowledgeEdited(Guid Id) : IDomainEvent;