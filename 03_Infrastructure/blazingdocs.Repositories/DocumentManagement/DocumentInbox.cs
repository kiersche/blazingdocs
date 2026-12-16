using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using blazingdocs.Repositories.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Document = blazingdocs.core.Model.Document;
using File = System.IO.File;

namespace blazingdocs.Repositories;

public record InboxItem(int Id, int TypeId, string Filename, string? Title, DateTime Created,
    DateTime Modified, DateTimeOffset? ReviewedAt);
public record DocumentEdit(int TypeId, Dictionary<int, string> Values, DateTime Modified, bool Reviewed);

public class DocumentInbox(DmsDbContext db, IFileRepository files, IOptions<FileStorageConfiguration> storage)
{
    public Task<TypeDefinition[]> Types() => DocumentCatalog.Read(db);

    public Task<List<InboxItem>> List() => db.Documents.AsNoTracking()
        .Where(d => d.Files.Any()).OrderByDescending(d => d.Created).ThenByDescending(d => d.DocumentId)
        .Select(d => new InboxItem(d.DocumentId, d.DocumentTypeId ?? DocumentSchema.Root,
            d.Files.OrderBy(f => f.FileId).First().OriginalFilename,
            d.Properties.Where(p => p.PropertyFieldId == DocumentSchema.Title)
                .Select(p => p.PropertyValue!.TextValue).FirstOrDefault(),
            d.Created, d.Modified, d.ReviewedAt)).ToListAsync();

    public async Task<int> Import(Stream stream, string name)
    {
        var path = await files.StoreFile(stream);
        try
        {
            var now = DateTime.UtcNow;
            var document = new Document
            {
                DocumentTypeId = DocumentSchema.Root, Created = now, Modified = now,
                Files = [new() { OriginalFilename = name, RelativePath = path.Value }]
            };
            db.Documents.Add(document);
            await db.SaveChangesAsync();
            return document.DocumentId;
        }
        catch
        {
            File.Delete(storage.Value.Resolve(path));
            throw;
        }
    }

    public async Task<Stream?> Open(int id)
    {
        var path = await db.Files.Where(f => f.DocumentId == id).OrderBy(f => f.FileId)
            .Select(f => f.RelativePath).FirstOrDefaultAsync();
        if (path == null) return null;
        return File.OpenRead(storage.Value.Resolve(new RelativePath(path)));
    }

    private Task<Document?> Load(int id) => db.Documents.Include(d => d.Properties)
        .ThenInclude(p => p.PropertyValue).SingleOrDefaultAsync(d => d.DocumentId == id);

    public async Task<DocumentEdit?> Read(int id)
    {
        var doc = await Load(id);
        return doc == null ? null : ToEdit(doc);
    }

    private static DocumentEdit ToEdit(Document doc) => new(doc.DocumentTypeId ?? DocumentSchema.Root,
        doc.Properties.ToDictionary(p => p.PropertyFieldId, p =>
            p.PropertyValue?.TextValue ?? p.PropertyValue?.DateValue?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            ?? p.PropertyValue?.MoneyValue?.ToString("0.00##", CultureInfo.InvariantCulture) ?? ""),
        doc.Modified, doc.ReviewedAt != null);

    public async Task<DocumentEdit?> Save(int id, DocumentEdit edit)
    {
        var doc = await Load(id);
        if (doc == null) return null;
        if (doc.Modified != edit.Modified) throw new DbUpdateConcurrencyException();
        var type = (await Types()).SingleOrDefault(t => t.Id == edit.TypeId)
            ?? throw new ArgumentException("Unbekannte Dokumentart.");
        var fields = type.Fields.ToDictionary(f => f.Id);
        if (edit.Values.Keys.Any(key => !fields.ContainsKey(key)))
            throw new ArgumentException("Ein Feld gehört nicht zur gewählten Dokumentart.");

        foreach (var property in doc.Properties.ToList())
        {
            if (!fields.ContainsKey(property.PropertyFieldId))
                throw new ArgumentException("Bitte zuerst die Angaben entfernen, die bei der neuen Dokumentart entfallen.");
            if (!string.IsNullOrWhiteSpace(edit.Values.GetValueOrDefault(property.PropertyFieldId))) continue;
            doc.Properties.Remove(property);
            db.Properties.Remove(property);
            if (property.PropertyValue != null) db.PropertyValues.Remove(property.PropertyValue);
        }

        foreach (var (key, input) in edit.Values)
        {
            if (string.IsNullOrWhiteSpace(input)) continue;
            var property = doc.Properties.SingleOrDefault(p => p.PropertyFieldId == key);
            if (property == null)
            {
                property = new Property { PropertyFieldId = key };
                doc.Properties.Add(property);
            }
            SetValue(property.PropertyValue ??= new(), fields[key], input.Trim());
        }

        doc.DocumentTypeId = type.Id;
        // Keep the concurrency token at PostgreSQL's microsecond precision.
        var now = DateTime.UtcNow;
        doc.Modified = now.AddTicks(-(now.Ticks % 10));
        doc.ReviewedAt = edit.Reviewed ? doc.ReviewedAt ?? DateTimeOffset.UtcNow : null;
        await db.SaveChangesAsync();
        return ToEdit(doc);
    }

    private static void SetValue(PropertyValue value, FieldDefinition field, string input)
    {
        switch (field.Type)
        {
            case nameof(PropertyType.Text) when !input.Contains('\0'):
                value.TextValue = input;
                break;
            case nameof(PropertyType.Date) when DateTime.TryParseExact(input, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var date):
                value.DateValue = date;
                break;
            case nameof(PropertyType.Money) when decimal.TryParse(input.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var money)
                && Math.Abs(money) < 1000000000000000m && decimal.Round(money, 4) == money:
                value.MoneyValue = money;
                break;
            default:
                throw new ArgumentException($"Ungültiger Wert für „{field.Name}“.");
        }
    }
}
