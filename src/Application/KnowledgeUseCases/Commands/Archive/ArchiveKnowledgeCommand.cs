using MediatR;

namespace Application.KnowledgeUseCases.Commands.Archive;

public record ArchiveKnowledgeCommand(Guid KnowledgeId) : IRequest;