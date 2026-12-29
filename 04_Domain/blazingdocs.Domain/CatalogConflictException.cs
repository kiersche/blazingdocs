using System;

namespace blazingdocs.Domain;

public sealed class CatalogConflictException(string message) : Exception(message);
