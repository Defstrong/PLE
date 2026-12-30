using MediatR;

namespace Application.KnowledgeUseCases.Commands.Edit;

public record EditKnowledgeCommand(EditKnowledgeDto EditKnowledgeDto) : IRequest;