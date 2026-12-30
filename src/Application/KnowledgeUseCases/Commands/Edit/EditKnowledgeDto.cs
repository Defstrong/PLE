using Domain.KnowledgeAggregate;
using System.ComponentModel.DataAnnotations;

namespace Application.KnowledgeUseCases.Commands.Edit;

public record EditKnowledgeDto(
    Guid KnowledgeId,
    string Title,
    string CoreIdea,
    string? WhenUsefully,
    IReadOnlyCollection<string>? Content,
    IReadOnlyCollection<RawSource>? RawSources);