using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using blazingdocs.core.Model;
using Microsoft.EntityFrameworkCore;

namespace blazingdocs.Repositories;

public record FieldDefinition(int Id, string Name, string Type, bool IsRecommended, int DisplayOrder);
public record TypeDefinition(int Id, string Name, int? ParentId, int[] Ancestors, FieldDefinition[] Fields);

internal static class DocumentCatalog
{
    internal static async Task<TypeDefinition[]> Read(DmsDbContext db)
    {
        var types = await db.DocumentTypes.AsNoTracking().Include(t => t.PropertyFields)
            .ToDictionaryAsync(t => t.DocumentTypeId);
        var overrides = (await db.PropertyFieldOverrides.AsNoTracking().ToListAsync())
            .ToLookup(o => o.DocumentTypeId);
        var resolved = new Dictionary<int, TypeDefinition>();
        var visiting = new HashSet<int>();

        TypeDefinition Resolve(int id)
        {
            if (resolved.TryGetValue(id, out var cached)) return cached;
            if (!visiting.Add(id)) throw new InvalidOperationException("Zyklus in den Dokumentarten.");
            var type = types[id];
            var parent = type.ParentId is int parentId ? Resolve(parentId) : null;
            var fields = parent?.Fields.ToDictionary(f => f.Id) ?? [];
            foreach (var change in overrides[id])
            {
                var field = fields[change.PropertyFieldId];
                fields[field.Id] = field with
                {
                    Name = change.Name ?? field.Name,
                    IsRecommended = change.IsRecommended ?? field.IsRecommended,
                    DisplayOrder = change.DisplayOrder ?? field.DisplayOrder
                };
            }
            foreach (var field in type.PropertyFields)
                fields.Add(field.PropertyFieldId, new(field.PropertyFieldId, field.Name,
                    field.PropertyType.ToString(), field.IsRecommended, field.DisplayOrder));

            visiting.Remove(id);
            return resolved[id] = new(id, type.Name, type.ParentId,
                parent == null ? [] : [..parent.Ancestors, parent.Id],
                fields.Values.OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id).ToArray());
        }

        return types.Keys.Order().Select(Resolve).ToArray();
    }
}
