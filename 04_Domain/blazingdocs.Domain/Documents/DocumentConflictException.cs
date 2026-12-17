using System;

namespace blazingdocs.Domain.Documents;

public sealed class DocumentConflictException(DocumentId documentId, Exception? innerException = null)
    : Exception($"Dokument {documentId.Value} wurde inzwischen geändert.", innerException);
