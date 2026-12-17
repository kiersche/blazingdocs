using System;

namespace blazingdocs.Domain;

public interface IDateTimeProvider
{
    DateTimeOffset Now { get; }

    DateOnly Today { get; }
}
