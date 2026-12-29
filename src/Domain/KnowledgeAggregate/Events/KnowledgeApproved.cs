using Domain.Common;

namespace Domain.KnowledgeAggregate.Events;

public record KnowledgeApproved(Guid Id) : IDomainEvent;