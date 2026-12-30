using MediatR;
using Application.Common;
using Domain.KnowledgeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Application.KnowledgeUseCases.Commands.ApplyEdits;

public class ApplyEditsKnowledgeHandler : IRequestHandler<ApplyEditsKnowledgeCommand>
{
    private readonly IPleDbContext _db;
    public ApplyEditsKnowledgeHandler(IPleDbContext db) => _db = db;

    public async Task Handle(ApplyEditsKnowledgeCommand request, CancellationToken ct)
    {
        Knowledge? knowledge = await _db.Knowledges
            .FirstOrDefaultAsync(k => k.Id == request.KnowledgeId, ct);

        knowledge?.ApplyEditDraft();

        await _db.SaveChangesAsync(ct);
    }
}