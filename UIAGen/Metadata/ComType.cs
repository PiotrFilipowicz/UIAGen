//------------------------------------------------------------------------------
// <copyright file="ComType.cs" company="Piotr Filipowicz">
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

namespace UiaAdapter;

internal abstract record ComType {
    internal sealed record Primitive(string Name) : ComType;
    internal sealed record Enum(string Name) : ComType;
    internal sealed record Interface(string Name) : ComType;
    internal sealed record Array(ComType Element) : ComType;
    internal sealed record Variant : ComType;
    internal sealed record Void : ComType;

    internal string ToCSharpName() => this switch {
        Primitive primitive => primitive.Name,
        Enum enumType => enumType.Name,
        Interface interfaceType => interfaceType.Name,
        Array array => $"{array.Element.ToCSharpName()}[]",
        Variant => "object",
        Void => "void",
        _ => throw new InvalidOperationException($"Unsupported COM type model: {GetType().Name}.")
    };

    internal static ComType FromCSharpName(string name) {
        if (string.IsNullOrWhiteSpace(name))
            return new Variant();
        return name switch {
            "void" => new Void(),
            "object" => new Variant(),
            "bool" or "byte" or "sbyte" or "short" or "ushort" or "int" or "uint" or
            "long" or "ulong" or "float" or "double" or "decimal" or "string" => new Primitive(name),
            _ when name.EndsWith("[]", StringComparison.Ordinal) => new Array(FromCSharpName(name[..^2])),
            _ when name.StartsWith("global::", StringComparison.Ordinal) => new Interface(name),
            _ => new Interface(name)
        };
    }
}
