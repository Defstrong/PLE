using MediatR;
using Application.Common;
using Domain.KnowledgeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Application.KnowledgeUseCases.Commands.Restore;

public class RestoreKnowledgeHandler : IRequestHandler<RestoreKnowledgeCommand>
{
    private readonly IPleDbContext _db;
    public RestoreKnowledgeHandler(IPleDbContext db) => _db = db;

    public async Task Handle(RestoreKnowledgeCommand request, CancellationToken cancellationToken)
    {
        Knowledge? knowledge = await _db.Knowledges
            .FirstOrDefaultAsync(k => k.Id == request.KnowledgeId, cancellationToken);

        knowledge?.Restore();

        await _db.SaveChangesAsync(cancellationToken);
    }
}