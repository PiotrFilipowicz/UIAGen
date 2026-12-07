//------------------------------------------------------------------------------
// <copyright file="ObjectOverrideRegistry.cs" company="Piotr Filipowicz">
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

internal sealed class ObjectOverrideRegistry {
    private readonly IReadOnlyDictionary<string, Dictionary<string, ObjectMethodTransform>> _profiles;

    internal ObjectOverrideRegistry(IReadOnlyDictionary<string, Dictionary<string, ObjectMethodTransform>> profiles) {
        _profiles = profiles;
        Validate();
    }

    internal bool TryResolve(string? profile, string? typeLibraryName, string adapterClassName,
        string typeName, string methodName, out ObjectMethodTransform transform) {
        transform = null!;
        if (profile is null || !_profiles.TryGetValue(profile, out Dictionary<string, ObjectMethodTransform>? methods))
            return false;

        if (!string.IsNullOrEmpty(typeLibraryName)) {
            if (methods.TryGetValue($"{typeLibraryName}.{typeName}.{methodName}", out transform!) ||
                methods.TryGetValue($"{typeLibraryName}.{methodName}", out transform!))
                return true;
        }
        if (!string.IsNullOrEmpty(adapterClassName)) {
            if (methods.TryGetValue($"{adapterClassName}.{typeName}.{methodName}", out transform!) ||
                methods.TryGetValue($"{adapterClassName}.{methodName}", out transform!))
                return true;
        }
        return methods.TryGetValue($"{typeName}.{methodName}", out transform!) ||
            methods.TryGetValue(methodName, out transform!);
    }

    private void Validate() {
        foreach (var (profile, methods) in _profiles) {
            if (string.IsNullOrWhiteSpace(profile))
                throw new InvalidOperationException("An object override profile has an empty name.");
            foreach (var (method, transform) in methods) {
                if (string.IsNullOrWhiteSpace(method))
                    throw new InvalidOperationException($"Profile '{profile}' contains an empty method key.");
                if (transform.ReturnKind is (ObjectParamKind.OptionalEnum or ObjectParamKind.Wrapper or
                    ObjectParamKind.WrapperArray or ObjectParamKind.ComProxies or ObjectParamKind.Objects) &&
                    string.IsNullOrWhiteSpace(transform.ReturnType)) {
                    throw new InvalidOperationException($"Override '{profile}.{method}' requires an explicit return type.");
                }
                if (transform.ReturnKind == ObjectParamKind.Union) {
                    if (transform.ReturnUnionTypes is null || transform.ReturnUnionTypes.Count < 2) {
                        throw new InvalidOperationException($"Override '{profile}.{method}' requires at least 2 return union case types.");
                    }
                    if (transform.ReturnUnionTypes.Count > 9) {
                        throw new InvalidOperationException($"Override '{profile}.{method}' supports at most 9 return union case types.");
                    }
                    foreach (string caseType in transform.ReturnUnionTypes) {
                        if (string.IsNullOrWhiteSpace(caseType)) {
                            throw new InvalidOperationException($"Override '{profile}.{method}' contains an empty return union case type.");
                        }
                    }
                }
                if (transform.Params is null)
                    continue;
                foreach (var (parameter, specification) in transform.Params) {
                    if (string.IsNullOrWhiteSpace(parameter))
                        throw new InvalidOperationException($"Override '{profile}.{method}' contains an empty parameter name.");
                    if (specification.Kind is (ObjectParamKind.OptionalEnum or ObjectParamKind.Wrapper) &&
                        string.IsNullOrWhiteSpace(specification.TypeName)) {
                        throw new InvalidOperationException($"Override '{profile}.{method}.{parameter}' requires an explicit type.");
                    }
                    if (specification.Kind == ObjectParamKind.Union) {
                        if (specification.UnionTypes is null || specification.UnionTypes.Count < 2) {
                            throw new InvalidOperationException($"Override '{profile}.{method}.{parameter}' requires at least 2 union case types.");
                        }
                        if (specification.UnionTypes.Count > 9) {
                            throw new InvalidOperationException($"Override '{profile}.{method}.{parameter}' supports at most 9 union case types.");
                        }
                        foreach (string caseType in specification.UnionTypes) {
                            if (string.IsNullOrWhiteSpace(caseType)) {
                                throw new InvalidOperationException($"Override '{profile}.{method}.{parameter}' contains an empty union case type.");
                            }
                        }
                    }
                }
            }
        }
    }
}
