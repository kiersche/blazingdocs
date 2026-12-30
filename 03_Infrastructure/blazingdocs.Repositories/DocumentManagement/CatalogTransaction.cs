using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace blazingdocs.Repositories;

internal static class CatalogTransaction
{
    internal static async Task<T> ExecuteChangeAsync<T>(IDmsDbContext dbContext,
        Func<Task<T>> changeAsync, CancellationToken cancellationToken)
    {
        try
        {
            await using IDbContextTransaction transaction = await dbContext.Database
                .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            T result = await changeAsync();
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (Exception exception) when (exception.GetBaseException() is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_PropertyFields_NormalizedName" })
        {
            throw new CatalogConflictException("Ein Feld mit diesem Namen existiert bereits.");
        }
        catch (Exception exception) when (exception is DbUpdateConcurrencyException ||
            exception.GetBaseException() is PostgresException { SqlState: PostgresErrorCodes.SerializationFailure
                or PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.DeadlockDetected })
        {
            throw new CatalogConflictException("Zuordnungen wurden inzwischen geändert. Bitte neu laden.");
        }
    }
}
