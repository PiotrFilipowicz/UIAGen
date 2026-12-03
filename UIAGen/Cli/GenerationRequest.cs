using System;
using System.Collections.Generic;

namespace UiaAdapter;

internal enum GenerationOperation {
    ExplicitModules,
    RegisteredLibraries
}

internal sealed record GenerationRequest(
    GenerationOperation Operation,
    IReadOnlyList<string> Modules,
    string? OutputFolder,
    string? AdapterName,
    IReadOnlyList<string> FolderFilters,
    bool Compile,
    bool ListOnly);
