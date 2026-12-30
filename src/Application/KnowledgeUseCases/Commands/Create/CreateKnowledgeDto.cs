using System.ComponentModel.DataAnnotations;
using Domain.KnowledgeAggregate;
namespace Application.KnowledgeUseCases.Commands.Create;

public record CreateKnowledgeDto(
    [Required] string Title,
    [Required] string CoreIdea,
    string? WhenUsefully,
    IReadOnlyCollection<string>? Content,
    IReadOnlyCollection<RawSource>? RawSources);