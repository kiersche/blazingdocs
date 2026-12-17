using System;

namespace blazingdocs.Domain.Documents;

public record DocumentModifiedTime(DateTimeOffset Value)
{
    public DocumentModifiedTime NextModifiedTime(DateTimeOffset currentTime)
    {
        // Keep the concurrency token strictly increasing at microsecond precision.
        DateTimeOffset utcTime = currentTime.ToUniversalTime();
        DateTimeOffset modifiedTime = utcTime.AddTicks(-(utcTime.Ticks % TimeSpan.TicksPerMicrosecond));
        return new(modifiedTime > Value ? modifiedTime : Value.AddMicroseconds(1));
    }
}
