using MediatR;
namespace Application.KnowledgeUseCases.Commands.Create;

public record CreateKnowledgeCommand(CreateKnowledgeDto CreateKnowledgeDto) : IRequest;