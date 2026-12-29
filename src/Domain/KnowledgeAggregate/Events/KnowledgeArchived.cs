using Domain.Common;

namespace Domain.KnowledgeAggregate.Events;

public record KnowledgeArchived(Guid Id) : IDomainEvent;