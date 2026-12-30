using MediatR;
using Application.Common;
using Microsoft.EntityFrameworkCore;
using Domain.KnowledgeAggregate;

namespace Application.KnowledgeUseCases.Commands.Approve;

public class ApproveKnowledgeHandler : IRequestHandler<ApproveKnowledgeCommand>
{
    private readonly IPleDbContext _db;

    public ApproveKnowledgeHandler(IPleDbContext db) => _db = db;

    public async Task Handle(ApproveKnowledgeCommand request, CancellationToken ct)
    {
        Knowledge? knowledge = await _db.Knowledges
            .Include(k => k.RawSources)
            .FirstOrDefaultAsync(k => k.Id == request.KnowledgeId, ct);

        if (knowledge == null)
            return;

        knowledge.Approve();

        await _db.SaveChangesAsync(ct);
    }
}