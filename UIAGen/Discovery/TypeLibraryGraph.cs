using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;

namespace UiaAdapter;

internal sealed class TypeLibraryGraph {
    private readonly Dictionary<Guid, DiscoveredTypeLib> _byGuid;

    internal IReadOnlyList<DiscoveredTypeLib> Libraries { get; }
    internal IReadOnlyList<DiscoveredTypeLib> PrimaryLibraries { get; }

    internal TypeLibraryGraph(IReadOnlyList<DiscoveredTypeLib> libraries) {
        Libraries = libraries;
        PrimaryLibraries = libraries.Where(library => library.IsPrimary).ToArray();
        _byGuid = libraries.ToDictionary(library => library.Guid);
    }

    internal bool TryGet(Guid guid, out DiscoveredTypeLib library) => _byGuid.TryGetValue(guid, out library!);
}

internal static class TypeLibraryGraphBuilder {
    internal static TypeLibraryGraph Build(
        IReadOnlyList<(string ProgId, ITypeLib TypeLib)> primaryLibraries,
        string adapterName) {
        if (primaryLibraries.Count == 0)
            throw new ArgumentException("At least one primary type library is required.", nameof(primaryLibraries));
        string rootNamespace = TypeLibDependencyScanner.SanitizeNamespace(adapterName);
        return new(TypeLibDependencyScanner.Discover(primaryLibraries, rootNamespace));
    }
}
