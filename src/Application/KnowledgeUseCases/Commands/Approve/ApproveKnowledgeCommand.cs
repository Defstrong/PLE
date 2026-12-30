using MediatR;

namespace Application.KnowledgeUseCases.Commands.Approve;

public record ApproveKnowledgeCommand(Guid KnowledgeId) : IRequest;