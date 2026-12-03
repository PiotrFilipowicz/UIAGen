//------------------------------------------------------------------------------
// <copyright file="GenerationRequest.cs" company="Piotr Filipowicz">
//     Copyright (c) 2026 Piotr Filipowicz.
//     SPDX-License-Identifier: LGPL-3.0-or-later WITH GCC-exception-3.1
//     Licensed under GNU LGPL v3 with Code Generation Exception.
// </copyright>
// <security>
//     Integrity Notice: Official commits, tags, and release artifacts of this
//     project are cryptographically signed.
// </security>
//------------------------------------------------------------------------------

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
