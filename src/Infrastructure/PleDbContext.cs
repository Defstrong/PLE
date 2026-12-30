using Application.Common;
using Domain.KnowledgeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class PleDbContext : DbContext, IPleDbContext
{
    public DbSet<Knowledge>  Knowledges => Set<Knowledge>();
}