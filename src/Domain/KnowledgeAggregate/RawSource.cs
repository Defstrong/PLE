using Domain.Common;
namespace Domain.KnowledgeAggregate;

public sealed class RawSource : BaseEntity
{
    private RawSource(string text, List<string>? filePaths = null)
    {
        if(filePaths != null)
            _filePaths = filePaths;

        Text = text;
    }

    private readonly List<string> _filePaths = new();
    public string Text { get; private set; }
    public IReadOnlyCollection<string> FilePaths => _filePaths.AsReadOnly();

    public static RawSource Create(string text, List<string>? files = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        if(files == null)
            return new (text);

        return new (text, files);
    }
}