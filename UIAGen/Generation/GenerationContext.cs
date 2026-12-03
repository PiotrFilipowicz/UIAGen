//------------------------------------------------------------------------------
// <copyright file="GenerationContext.cs" company="Piotr Filipowicz">
//     Copyright (c) 2026 Piotr Filipowicz.
//     SPDX-License-Identifier: LGPL-3.0-or-later WITH GCC-exception-3.1
//     Licensed under GNU LGPL v3 with Code Generation Exception.
// </copyright>
// <security>
//     Integrity Notice: Official commits, tags, and release artifacts of this
//     project are cryptographically signed.
// </security>
//------------------------------------------------------------------------------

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
