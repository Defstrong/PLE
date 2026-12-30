using MediatR;

namespace Application.KnowledgeUseCases.Commands.CancelEdits;

public record CancelEditsKnowledgeCommand(Guid KnowledgeId) : IRequest;