using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class PaperLocationContract
{
    public required int? ContainerId { get; init; }
    public int? Index { get; init; }

    public PaperLocation ToDomain()
    {
        return new(ContainerId is null ? null : new(ContainerId.Value), Index is null ? null : new(Index.Value));
    }

    public static PaperLocationContract FromDomain(PaperLocation location)
    {
        return new() { ContainerId = location.ContainerId?.Value, Index = location.Index?.Value };
    }
}
