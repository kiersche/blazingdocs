using blazingdocs.Domain;

namespace blazingdocs.Contracts;

public sealed class ConfigurationContract
{
    public required string StorageRootPath { get; init; }

    public Domain.Configuration ToDomain()
    {
        return new(
        new(StorageRootPath));
    }

    public static ConfigurationContract FromDomain(Domain.Configuration configuration)
    {
        return new()
        {
            StorageRootPath = configuration.StorageRootPath.Value
        };
    }
}
