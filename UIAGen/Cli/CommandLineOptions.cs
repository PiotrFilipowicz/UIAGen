//------------------------------------------------------------------------------
// <copyright file="CommandLineOptions.cs" company="Piotr Filipowicz">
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

internal enum GenerationMode {
    Explicit,
    All,
    MicrosoftOffice,
    MicrosoftOfficeAll,
    Adobe,
    AutoCad
}

internal sealed record CommandLineOptions(
    bool ShowHelp,
    bool ShowVersion,
    GenerationMode Mode,
    bool ListOnly,
    bool Compile,
    IReadOnlyList<string> Positional,
    IReadOnlyList<string> FolderFilters);
