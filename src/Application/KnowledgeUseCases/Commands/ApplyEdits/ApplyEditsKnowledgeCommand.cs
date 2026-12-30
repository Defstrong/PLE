using MediatR;
using Domain.KnowledgeAggregate;

namespace Application.KnowledgeUseCases.Commands.ApplyEdits;

public record ApplyEditsKnowledgeCommand(Guid KnowledgeId) : IRequest;