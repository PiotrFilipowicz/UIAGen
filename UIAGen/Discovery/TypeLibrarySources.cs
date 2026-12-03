//------------------------------------------------------------------------------
// <copyright file="TypeLibrarySources.cs" company="Piotr Filipowicz">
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
using System.IO;
using System.Runtime.InteropServices.ComTypes;

namespace UiaAdapter;

internal readonly record struct TypeLibraryInput(string Source, ITypeLib TypeLibrary);

internal interface ITypeLibrarySource {
    bool TryResolve(string input, out TypeLibraryInput resolved);
}

internal sealed class FileTypeLibrarySource : ITypeLibrarySource {
    public bool TryResolve(string input, out TypeLibraryInput resolved) {
        resolved = default;
        if (!File.Exists(input))
            return false;
        string path = Path.GetFullPath(input);
        ITypeLib? library = TlbResolver.Loader.TypeLibFromFile(path);
        if (library is null)
            return false;
        resolved = new(path, library);
        return true;
    }
}

internal sealed class RegisteredTypeLibrarySource : ITypeLibrarySource {
    public bool TryResolve(string input, out TypeLibraryInput resolved) {
        resolved = default;
        ITypeLib? library = TlbResolver.Finder.TypeLibFromName(input);
        if (library is null)
            return false;
        resolved = new(input, library);
        return true;
    }
}

internal sealed class CompositeTypeLibrarySource : ITypeLibrarySource {
    private readonly IReadOnlyList<ITypeLibrarySource> _sources;

    internal CompositeTypeLibrarySource(params ITypeLibrarySource[] sources) => _sources = sources;

    public bool TryResolve(string input, out TypeLibraryInput resolved) {
        foreach (ITypeLibrarySource source in _sources) {
            if (source.TryResolve(input, out resolved))
                return true;
        }
        resolved = default;
        return false;
    }

    internal static CompositeTypeLibrarySource CreateDefault() =>
        new(new FileTypeLibrarySource(), new RegisteredTypeLibrarySource());
}
