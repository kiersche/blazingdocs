using System;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices;

internal class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;

    public DateOnly Today => DateOnly.FromDateTime(Now.LocalDateTime);
}
