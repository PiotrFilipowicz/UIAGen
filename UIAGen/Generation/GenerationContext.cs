using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;

namespace UiaAdapter;

internal sealed record GenerationContext(
    string AdapterName,
    string RootNamespace,
    string OutputFolder,
    bool Compile,
    bool ListOnly,
    TypeLibraryGraph TypeLibraries) {
    internal static GenerationContext Create(
        IReadOnlyList<(string ProgId, ITypeLib TypeLib)> primaryLibraries,
        string adapterName,
        string outputFolder,
        bool compile,
        bool listOnly) {
        TypeLibraryGraph graph = TypeLibraryGraphBuilder.Build(primaryLibraries, adapterName);
        return new(adapterName, TypeLibDependencyScanner.SanitizeNamespace(adapterName), outputFolder,
            compile, listOnly, graph);
    }
}
