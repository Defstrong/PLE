using MediatR;
using Application.Common;
using Domain.KnowledgeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Application.KnowledgeUseCases.Commands.Edit;

public class EditKnowledgeHandler : IRequestHandler<EditKnowledgeCommand>
{
    private readonly IPleDbContext _db;

    public EditKnowledgeHandler(IPleDbContext db) => _db = db;

    public async Task Handle(EditKnowledgeCommand request, CancellationToken ct)
    {
        Knowledge? knowledge = await _db.Knowledges
            .FirstOrDefaultAsync(k => k.Id == request.EditKnowledgeDto.KnowledgeId, ct);

        if (knowledge == null)
            return;

        ApplyAdditionalParams(request.EditKnowledgeDto, knowledge);

        _db.Knowledges.Update(knowledge);

        await _db.SaveChangesAsync(ct);
    }

    private static void ApplyAdditionalParams(EditKnowledgeDto editKnowledgeDto, Knowledge knowledge)
    {
        if(!string.IsNullOrWhiteSpace(editKnowledgeDto.Title))
            knowledge.MajorEdit(editKnowledgeDto.Title);
        if(!string.IsNullOrWhiteSpace(editKnowledgeDto.CoreIdea))
            knowledge.MajorEdit(editKnowledgeDto.CoreIdea);
        if (editKnowledgeDto.Content?.Count > 0)
            knowledge.AddContent(editKnowledgeDto.Content);
        if (editKnowledgeDto.RawSources?.Count > 0)
            knowledge.AddRawSource(editKnowledgeDto.RawSources);
        if(!string.IsNullOrWhiteSpace(editKnowledgeDto.WhenUsefully))
            knowledge.MajorEdit(whenUsefully: editKnowledgeDto.WhenUsefully);
    }
}