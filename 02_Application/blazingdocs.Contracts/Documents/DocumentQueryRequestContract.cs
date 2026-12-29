using System;
using System.Linq;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class DocumentQueryRequestContract
{
    public string? Text { get; init; }
    public int? TypeId { get; init; }
    public int[]? CategoryIds { get; init; }
    public int? ContainerId { get; init; }
    public bool? Reviewed { get; init; }
    public DateOnly? DateFrom { get; init; }
    public DateOnly? DateTo { get; init; }
    public int Offset { get; init; }
    public int Limit { get; init; } = 50;

    public DocumentQuery ToDomain()
    {
        return new(string.IsNullOrWhiteSpace(Text) ? null : new(Text.Trim()),
            TypeId is null ? null : new(TypeId.Value),
            CategoryIds?.Distinct().Select(categoryId => new CategoryId(categoryId)).ToArray() ?? [],
            ContainerId is null ? null : new(ContainerId.Value),
            Reviewed is null ? null : new(Reviewed.Value),
            DateFrom is null ? null : new(DateFrom.Value),
            DateTo is null ? null : new(DateTo.Value), Offset, Limit);
    }

    public static DocumentQueryRequestContract FromDomain(DocumentQuery query)
    {
        return new()
        {
            Text = query.Text?.Value,
            TypeId = query.TypeId?.Value,
            CategoryIds = query.CategoryIds.Select(categoryId => categoryId.Value).ToArray(),
            ContainerId = query.ContainerId?.Value,
            Reviewed = query.Reviewed?.Value,
            DateFrom = query.DateFrom?.Value,
            DateTo = query.DateTo?.Value,
            Offset = query.Offset,
            Limit = query.Limit
        };
    }
}
