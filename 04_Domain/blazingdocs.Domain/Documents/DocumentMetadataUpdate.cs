using System.Collections.Generic;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.Documents;

public record DocumentMetadataUpdate(
    DocumentTypeId DocumentTypeId,
    IReadOnlyList<PropertyInput> PropertyInputs,
    DocumentModifiedTime ExpectedDocumentModifiedTime,
    CategoryId[]? CategoryIds = null,
    PaperLocation? Paper = null);
