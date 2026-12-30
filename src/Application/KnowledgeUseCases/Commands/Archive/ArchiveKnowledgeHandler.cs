using Application.Common;
using Domain.KnowledgeAggregate;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.KnowledgeUseCases.Commands.Archive;

public class ArchiveKnowledgeHandler : IRequestHandler<ArchiveKnowledgeCommand>
{
    private readonly IPleDbContext _db;

    public ArchiveKnowledgeHandler(IPleDbContext db) => _db = db;

    public async Task Handle(ArchiveKnowledgeCommand request, CancellationToken ct)
    {
        Knowledge? knowledge = await _db.Knowledges
            .FirstOrDefaultAsync(k => k.Id == request.KnowledgeId, ct);

        knowledge?.Archived();

        await _db.SaveChangesAsync(ct);
    }
}