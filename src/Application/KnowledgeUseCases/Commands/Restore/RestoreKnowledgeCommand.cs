using MediatR;

namespace Application.KnowledgeUseCases.Commands.Restore;

public record RestoreKnowledgeCommand(Guid KnowledgeId) : IRequest;