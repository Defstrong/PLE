using MediatR;
using Application.Common;
using Domain.KnowledgeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Application.KnowledgeUseCases.Commands.CancelEdits;

public class CancelEditsKnowledgeHandler : IRequestHandler<CancelEditsKnowledgeCommand>
{
    private readonly IPleDbContext _db;
    public CancelEditsKnowledgeHandler(IPleDbContext db) =>  _db = db;

    public async Task Handle(CancelEditsKnowledgeCommand request, CancellationToken ct)
    {
        Knowledge? knowledge = await _db.Knowledges
            .FirstOrDefaultAsync(k => k.Id == request.KnowledgeId, ct);

        knowledge?.CancelEditDraft();

        await _db.SaveChangesAsync(ct);
    }
}