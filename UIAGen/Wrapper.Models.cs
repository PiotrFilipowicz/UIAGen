//------------------------------------------------------------------------------
// <copyright file="Wrapper.Models.cs" company="Piotr Filipowicz">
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

namespace UiaAdapter;

internal sealed record IndexerModel(bool HasGet, bool HasSet, bool HasSetPut, bool HasSetRef, int ParameterCount,
    string RawType, string WrapperType);

internal sealed record MemberModel(Dictionary<string, PropModel> Properties,
    List<FuncModel> Methods, IndexerModel Indexer);

internal sealed class PropModel {
    internal string Name { get; set; } = "";
    internal int DispId { get; set; }
    internal string RawType { get; set; } = "";
    internal string RawSetType { get; set; } = "";
    internal bool HasGet { get; set; }
    internal bool HasSet { get; set; }
    internal bool HasSetPut { get; set; }
    internal bool IsSetRef { get; set; }
}

internal enum ParamDirection { In, Out, Ref }

internal sealed record ParamModel(string Name, string RawType, bool IsOptional, bool HasDefault,
    object? DefaultValue, string? FirstEnumMember, bool IsInterface,
    ParamDirection Direction = ParamDirection.In, ushort NativeByRefVt = 0);

internal sealed class FuncModel {
    internal string Name { get; set; } = "";
    internal int DispId { get; set; }
    internal string RawReturnType { get; set; } = "void";
    internal List<ParamModel> Params { get; set; } = new();
}
