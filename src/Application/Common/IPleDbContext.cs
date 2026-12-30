using Domain.KnowledgeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Application.Common;

public interface IPleDbContext
{
    public DbSet<Knowledge>  Knowledges { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}