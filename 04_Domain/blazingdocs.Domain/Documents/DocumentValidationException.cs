using System;

namespace blazingdocs.Domain.Documents;

public sealed class DocumentValidationException(string message) : Exception(message);
