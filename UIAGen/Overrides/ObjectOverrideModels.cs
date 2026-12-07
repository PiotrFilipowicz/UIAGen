//------------------------------------------------------------------------------
// <copyright file="ObjectOverrideModels.cs" company="Piotr Filipowicz">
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

internal enum ObjectParamKind {
    DoubleArray,
    ShortArray,
    IntArray,
    StringArray,
    StringVariantArray,
    ObjectArray,
    DispatchArray,
    DoubleMatrix,
    FloatMatrix,
    OptionalString,
    OptionalBool,
    OptionalInt,
    OptionalEnum,
    Wrapper,
    WrapperArray,
    ComProxies,
    Objects,
    Union
}

internal sealed record ObjectParamSpec(ObjectParamKind Kind, string? TypeName = null, IReadOnlyList<string>? UnionTypes = null);

internal sealed record ObjectMethodTransform(
    ObjectParamKind? ReturnKind = null,
    Dictionary<string, ObjectParamSpec>? Params = null,
    string? ReturnType = null,
    IReadOnlyList<string>? ReturnUnionTypes = null) {
    internal ObjectMethodTransform(params (string Param, ObjectParamKind Kind)[] parameters)
        : this((ObjectParamKind?)null, ToDictionary(parameters)) { }

    internal ObjectMethodTransform(ObjectParamKind returnKind, params (string Param, ObjectParamKind Kind)[] parameters)
        : this((ObjectParamKind?)returnKind, ToDictionary(parameters)) { }

    internal ObjectMethodTransform(ObjectParamKind returnKind, string returnType,
        params (string Param, ObjectParamKind Kind)[] parameters)
        : this((ObjectParamKind?)returnKind, ToDictionary(parameters), returnType) { }

    internal ObjectMethodTransform WithEnums(params (string Param, string EnumType)[] enums) {
        var result = CopyParameters();
        foreach (var (parameter, enumType) in enums)
            result[parameter] = new ObjectParamSpec(ObjectParamKind.OptionalEnum, enumType);
        return this with { Params = result };
    }

    internal ObjectMethodTransform WithWrappers(params (string Param, string WrapperType)[] wrappers) {
        var result = CopyParameters();
        foreach (var (parameter, wrapperType) in wrappers)
            result[parameter] = new ObjectParamSpec(ObjectParamKind.Wrapper, wrapperType);
        return this with { Params = result };
    }

    internal ObjectMethodTransform WithReturn(ObjectParamKind returnKind, string? returnType = null) =>
        this with { ReturnKind = returnKind, ReturnType = returnType };

    internal ObjectMethodTransform WithReturnWrapper(string wrapperType) =>
        this with { ReturnKind = ObjectParamKind.Wrapper, ReturnType = wrapperType };

    internal ObjectMethodTransform WithReturnArray(string elementType) =>
        this with { ReturnKind = ObjectParamKind.WrapperArray, ReturnType = elementType };

    internal ObjectMethodTransform WithReturnComProxies(string itemType) =>
        this with { ReturnKind = ObjectParamKind.ComProxies, ReturnType = itemType };

    internal ObjectMethodTransform WithReturnObjects(string itemType) =>
        this with { ReturnKind = ObjectParamKind.Objects, ReturnType = itemType };
    
    internal ObjectMethodTransform WithReturnUnion(params string[] caseTypes) =>
        this with { ReturnKind = ObjectParamKind.Union, ReturnType = null, ReturnUnionTypes = caseTypes }; 
    
    internal ObjectMethodTransform WithUnions(params (string Param, string[] CaseTypes)[] unions) {
        var result = CopyParameters();
        foreach (var (parameter, caseTypes) in unions)
            result[parameter] = new ObjectParamSpec(ObjectParamKind.Union, UnionTypes: caseTypes);
        return this with { Params = result };
    }
    private Dictionary<string, ObjectParamSpec> CopyParameters() => Params is null
        ? new Dictionary<string, ObjectParamSpec>(StringComparer.OrdinalIgnoreCase)
        : new Dictionary<string, ObjectParamSpec>(Params, StringComparer.OrdinalIgnoreCase);

    private static Dictionary<string, ObjectParamSpec> ToDictionary((string Param, ObjectParamKind Kind)[] parameters) {
        var result = new Dictionary<string, ObjectParamSpec>(StringComparer.OrdinalIgnoreCase);
        foreach (var (parameter, kind) in parameters)
            result[parameter] = new ObjectParamSpec(kind);
        return result;
    }
}
