using System.Collections.Generic;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Domain;

public static class CatalogRules
{
    public static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Contains('\0'))
        {
            throw new DocumentValidationException("Bitte einen gültigen Namen angeben.");
        }

        return name.Trim();
    }

    public static void ValidateParent<TId>(TId itemId, TId? parentId, IReadOnlyDictionary<TId, TId?> parents)
        where TId : class
    {
        HashSet<TId> visited = [itemId];
        while (parentId is not null)
        {
            if (!visited.Add(parentId))
            {
                throw new DocumentValidationException("Die Zuordnung würde einen Zyklus erzeugen.");
            }

            if (!parents.TryGetValue(parentId, out parentId))
            {
                throw new DocumentValidationException("Das übergeordnete Element existiert nicht.");
            }
        }
    }

    public static void EnsureUnused(bool inUse)
    {
        if (inUse)
        {
            throw new CatalogConflictException("Der Eintrag wird noch verwendet.");
        }
    }
}
