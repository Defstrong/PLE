using Domain.KnowledgeAggregate;

namespace Domain.Test.KnowledgeUnitTests;

internal static class KnowledgeFactory
{
    public const string TitleDefault = "Default title";
    public const string CoreIdeaDefault = "Default core idea";
    public const string ContentDefault = "Default content";
    public const string RawSourceDefault = "Default raw source";

    public static Knowledge CreateDraft(
        string title = TitleDefault,
        string coreIdea = CoreIdeaDefault,
        string content = ContentDefault)
    {
        var knowledge = Knowledge.Create(title, coreIdea);
        knowledge.AddContent(content);
        knowledge.AddRawSource(RawSource.Create(RawSourceDefault));
        return knowledge;
    }

    public static Knowledge CreateActive(string content = ContentDefault)
    {
        var knowledge = CreateDraft(content: content);
        knowledge.Approve();
        knowledge.ClearDomainEvents();
        return knowledge;
    }
}