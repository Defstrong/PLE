using Application.Common;
using MediatR;
using Domain.KnowledgeAggregate;

namespace Application.KnowledgeUseCases.Commands.Create;

public class CreateKnowledgeHandler : IRequestHandler<CreateKnowledgeCommand>
{
    private readonly IPleDbContext _db;

    public CreateKnowledgeHandler(IPleDbContext db) => _db = db;

    public async Task Handle(CreateKnowledgeCommand request, CancellationToken ct)
    {
        Knowledge newKnowledge = Knowledge.Create(
            title: request.CreateKnowledgeDto.Title,
            coreIdea: request.CreateKnowledgeDto.CoreIdea);

        ApplyAdditionalParams(request.CreateKnowledgeDto, newKnowledge);

        await _db.Knowledges.AddAsync(newKnowledge, ct);

        await _db.SaveChangesAsync(ct);
    }

    private static void ApplyAdditionalParams(CreateKnowledgeDto createKnowledgeDto, Knowledge knowledge)
    {
        if (createKnowledgeDto.Content?.Count > 0)
            knowledge.AddContent(createKnowledgeDto.Content);
        if (createKnowledgeDto.RawSources?.Count > 0)
            knowledge.AddRawSource(createKnowledgeDto.RawSources);
        if(!string.IsNullOrWhiteSpace(createKnowledgeDto.WhenUsefully))
            knowledge.MajorEdit(whenUsefully: createKnowledgeDto.WhenUsefully);
    }
}