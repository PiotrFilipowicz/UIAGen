//------------------------------------------------------------------------------
// <copyright file="Wrapper.MemberReader.cs" company="Piotr Filipowicz">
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
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace UiaAdapter;

public partial class UiaAdapterWrapper {
    private static bool TryReadDefaultValue(PARAMDESC paramDesc, out object? defaultValue) {
        defaultValue = null;
        if ((paramDesc.wParamFlags & PARAMFLAG.PARAMFLAG_FHASDEFAULT) == 0 || paramDesc.lpVarValue == IntPtr.Zero)
            return false;

        // PARAMDESCEX: ULONG cBytes (4 bajty + 4 bajty wyrównania) + VARIANTARG varDefaultValue (offset 8)
        nint pVariant = paramDesc.lpVarValue + 8;
        ushort vt = unchecked((ushort)Marshal.ReadInt16(pVariant));
        if (vt == (ushort)VarEnum.VT_ERROR && Marshal.ReadInt32(pVariant, 8) == unchecked((int)0x80020004)) {
            defaultValue = Type.Missing;
            return true;
        }

        object? managed = Marshal.GetObjectForNativeVariant(pVariant);
        defaultValue = managed is DBNull ? null : managed;
        return true;
    }

    private static string? ReadFirstEnumMember(TYPEDESC descriptor, ITypeInfo typeInfo) {
        for (int depth = 0; depth < 8; depth++) {
            if ((VarEnum)descriptor.vt == VarEnum.VT_PTR) {
                if (descriptor.lpValue == IntPtr.Zero)
                    return null;
                descriptor = Marshal.PtrToStructure<TYPEDESC>(descriptor.lpValue);
                continue;
            }

            if ((VarEnum)descriptor.vt != VarEnum.VT_USERDEFINED)
                return null;

            typeInfo.GetRefTypeInfo(unchecked((int)descriptor.lpValue), out ITypeInfo refInfo);
            using var attributes = TypeInfoDescriptor.TypeAttributes(refInfo);
            TYPEATTR attr = Marshal.PtrToStructure<TYPEATTR>(attributes.Pointer);

            if (attr.typekind == TYPEKIND.TKIND_ALIAS) {
                descriptor = attr.tdescAlias;
                typeInfo = refInfo;
                continue;
            }

            if (attr.typekind != TYPEKIND.TKIND_ENUM || attr.cVars == 0)
                return null;

            using var variable = TypeInfoDescriptor.Variable(refInfo, 0);
            VARDESC varDesc = Marshal.PtrToStructure<VARDESC>(variable.Pointer);
            refInfo.GetDocumentation(varDesc.memid, out string name, out _, out _, out _);
            return Sanitize(name);
        }

        return null;
    }

    private static (int PtrDepth, bool IsInterface, ushort NativeLeafVt) AnalyzeParamType(TYPEDESC descriptor, ITypeInfo typeInfo) {
        int ptrDepth = 0;
        TYPEDESC current = descriptor;
        ITypeInfo currentInfo = typeInfo;

        for (int depth = 0; depth < 16; depth++) {
            VarEnum vt = (VarEnum)current.vt;
            if (vt == VarEnum.VT_PTR) {
                if (current.lpValue == IntPtr.Zero)
                    break;
                ptrDepth++;
                current = Marshal.PtrToStructure<TYPEDESC>(current.lpValue);
                continue;
            }

            if (vt == VarEnum.VT_USERDEFINED && current.lpValue != IntPtr.Zero) {
                try {
                    currentInfo.GetRefTypeInfo(unchecked((int)current.lpValue), out ITypeInfo refInfo);
                    if (refInfo != null) {
                        using var attributes = TypeInfoDescriptor.TypeAttributes(refInfo);
                        TYPEATTR attr = Marshal.PtrToStructure<TYPEATTR>(attributes.Pointer);
                        if (attr.typekind == TYPEKIND.TKIND_ALIAS) {
                            current = attr.tdescAlias;
                            currentInfo = refInfo;
                            continue;
                        }

                        bool isInterface = attr.typekind is TYPEKIND.TKIND_DISPATCH or TYPEKIND.TKIND_INTERFACE or TYPEKIND.TKIND_COCLASS;
                        ushort userVt = attr.typekind switch {
                            TYPEKIND.TKIND_ENUM => (ushort)VarEnum.VT_I4,
                            TYPEKIND.TKIND_DISPATCH or TYPEKIND.TKIND_COCLASS => (ushort)VarEnum.VT_DISPATCH,
                            TYPEKIND.TKIND_INTERFACE => (attr.wTypeFlags & (TYPEFLAGS.TYPEFLAG_FDISPATCHABLE | TYPEFLAGS.TYPEFLAG_FDUAL)) != 0
                                ? (ushort)VarEnum.VT_DISPATCH
                                : (ushort)VarEnum.VT_UNKNOWN,
                            _ => (ushort)VarEnum.VT_VARIANT
                        };
                        return (ptrDepth, isInterface, userVt);
                    }
                }
                catch { }
                return (ptrDepth, false, (ushort)VarEnum.VT_VARIANT);
            }

            if (vt is VarEnum.VT_DISPATCH or VarEnum.VT_UNKNOWN)
                return (ptrDepth, true, (ushort)vt);

            if (vt == VarEnum.VT_SAFEARRAY) {
                ushort elemVt = ResolveSafeArrayElementVarType(current.lpValue, currentInfo);
                return (ptrDepth, false, (ushort)(0x2000 | elemVt));
            }

            if ((vt & VarEnum.VT_ARRAY) != 0)
                return (ptrDepth, false, (ushort)vt);

            return (ptrDepth, false, NormalizeScalarByRefVarType(vt));
        }

        return (ptrDepth, false, (ushort)VarEnum.VT_VARIANT);
    }

    private static ushort ResolveSafeArrayElementVarType(nint pElementDesc, ITypeInfo ownerInfo) {
        if (pElementDesc == IntPtr.Zero)
            return (ushort)VarEnum.VT_VARIANT;
        try {
            TYPEDESC elemDesc = Marshal.PtrToStructure<TYPEDESC>(pElementDesc);
            var (_, isInterface, leafVt) = AnalyzeParamType(elemDesc, ownerInfo);
            if (isInterface)
                return leafVt;
            return (leafVt & 0x2000) != 0 ? (ushort)VarEnum.VT_VARIANT : leafVt;
        }
        catch {
            return (ushort)VarEnum.VT_VARIANT;
        }
    }

    private static ushort NormalizeScalarByRefVarType(VarEnum vt) => vt switch {
        VarEnum.VT_I2 or VarEnum.VT_I4 or VarEnum.VT_R4 or VarEnum.VT_R8 or
        VarEnum.VT_CY or VarEnum.VT_DATE or VarEnum.VT_BSTR or VarEnum.VT_DISPATCH or
        VarEnum.VT_ERROR or VarEnum.VT_BOOL or VarEnum.VT_VARIANT or VarEnum.VT_UNKNOWN or
        VarEnum.VT_DECIMAL or VarEnum.VT_I1 or VarEnum.VT_UI1 or VarEnum.VT_UI2 or
        VarEnum.VT_UI4 or VarEnum.VT_I8 or VarEnum.VT_UI8 or VarEnum.VT_INT or VarEnum.VT_UINT => (ushort)vt,
        _ => (ushort)VarEnum.VT_VARIANT
    };

    private static readonly Guid IID_IUnknown = new("00000000-0000-0000-C000-000000000046");
    private static readonly Guid IID_IDispatch = new("00020400-0000-0000-C000-000000000046");

    private static bool TryGetDualCounterpart(ITypeInfo source, out ITypeInfo? dualInfo) {
        dualInfo = null;
        try {
            source.GetRefTypeOfImplType(-1, out int href);
            source.GetRefTypeInfo(href, out dualInfo);
            return dualInfo != null;
        }
        catch {
            return false;
        }
    }

    private FuncModel ReadMethod(ITypeInfo typeInfo, FUNCDESC descriptor, string name,
        string[] names, int nameCount, int paramCount, TYPEDESC returnTypeDesc) {
        var method = new FuncModel {
            Name = name,
            DispId = descriptor.memid,
            RawReturnType = ResolveRawReturnTypeName(returnTypeDesc, typeInfo)
        };
        var usedParamNames = new HashSet<string>(StringComparer.Ordinal);
        for (int index = 0; index < paramCount; index++) {
            nint pointer = descriptor.lprgelemdescParam + index * Marshal.SizeOf<ELEMDESC>();
            ELEMDESC parameter = Marshal.PtrToStructure<ELEMDESC>(pointer);
            PARAMFLAG flags = parameter.desc.paramdesc.wParamFlags;
            if ((flags & PARAMFLAG.PARAMFLAG_FLCID) != 0)
                continue;
            string rawType = ResolveRawTypeName(parameter.tdesc, typeInfo);
            string rawParamName = index + 1 < nameCount ? names[index + 1] : string.Empty;
            string parameterName = Sanitize(rawParamName, $"arg{index}");
            if (!usedParamNames.Add(parameterName)) {
                parameterName = $"arg{index}";
                while (!usedParamNames.Add(parameterName))
                    parameterName += "_";
            }
            bool hasDefault = TryReadDefaultValue(parameter.desc.paramdesc, out object? defaultValue);
            bool descriptorOptional = descriptor.cParamsOpt > 0 && index >= paramCount - descriptor.cParamsOpt;
            bool isOptional = descriptorOptional || (flags & (PARAMFLAG.PARAMFLAG_FOPT | PARAMFLAG.PARAMFLAG_FHASDEFAULT)) != 0;
            bool isEnum = KnownEnums.Contains(rawType) || KnownExternalEnums.Contains(rawType);
            string? firstEnumMember = isOptional && isEnum && (!hasDefault || defaultValue is null || defaultValue == Type.Missing)
                ? ReadFirstEnumMember(parameter.tdesc, typeInfo)
                : null;

            var (ptrDepth, isInterface, nativeLeafVt) = AnalyzeParamType(parameter.tdesc, typeInfo);
            int effectivePtrDepth = isInterface ? ptrDepth - 1 : ptrDepth;

            ParamDirection direction = ParamDirection.In;
            ushort nativeByRefVt = 0;
            if (effectivePtrDepth >= 1 && (flags & PARAMFLAG.PARAMFLAG_FOUT) != 0) {
                direction = (flags & PARAMFLAG.PARAMFLAG_FIN) != 0
                    ? ParamDirection.Ref
                    : ParamDirection.Out;
                nativeByRefVt = nativeLeafVt;
            }

            method.Params.Add(new ParamModel(parameterName, rawType, isOptional, hasDefault, defaultValue, firstEnumMember, isInterface, direction, nativeByRefVt));
        }
        return method;
    }

    // Native descriptors are consumed here; the emitter receives managed data only.
    private MemberModel ReadMembers(ITypeInfo typeInfo, string itemName, bool isCollection) {
        bool indexerHasGet = false;
        bool indexerHasSet = false;
        bool indexerHasSetPut = false;
        bool indexerHasSetRef = false;
        int indexerParamCount = 1;
        string indexerRawRet = "ComProxy";
        string indexerWrapRet = "ComProxy";

        Dictionary<string, PropModel> props = new(StringComparer.OrdinalIgnoreCase);
        List<FuncModel> funcs = new();

        var visitedGuids = new HashSet<Guid>();
        var queue = new Queue<ITypeInfo>();
        queue.Enqueue(typeInfo);

        while (queue.Count > 0) {
            ITypeInfo currentInfo = queue.Dequeue();
            using var currentAttrLease = TypeInfoDescriptor.TypeAttributes(currentInfo);
            TYPEATTR currentAttr = Marshal.PtrToStructure<TYPEATTR>(currentAttrLease.Pointer);

            if (currentAttr.guid == IID_IUnknown || currentAttr.guid == IID_IDispatch)
                continue;
            if (currentAttr.guid != Guid.Empty && !visitedGuids.Add(currentAttr.guid))
                continue;

            ITypeInfo? memberInfo = null;
            bool isInterfaceView = false;
            if (currentAttr.typekind == TYPEKIND.TKIND_DISPATCH) {
                memberInfo = currentInfo;
            }
            else if (currentAttr.typekind == TYPEKIND.TKIND_INTERFACE) {
                if ((currentAttr.wTypeFlags & TYPEFLAGS.TYPEFLAG_FDUAL) != 0 &&
                    TryGetDualCounterpart(currentInfo, out ITypeInfo? dispInfo) &&
                    dispInfo != null) {
                    using var dispAttrLease = TypeInfoDescriptor.TypeAttributes(dispInfo);
                    TYPEATTR dispAttr = Marshal.PtrToStructure<TYPEATTR>(dispAttrLease.Pointer);
                    if (dispAttr.typekind == TYPEKIND.TKIND_DISPATCH) {
                        memberInfo = dispInfo;
                    }
                    else {
                        memberInfo = currentInfo;
                        isInterfaceView = true;
                    }
                }
                else {
                    memberInfo = currentInfo;
                    isInterfaceView = true;
                }
            }

            if (memberInfo != null) {
                using var memberAttrLease = TypeInfoDescriptor.TypeAttributes(memberInfo);
                TYPEATTR memberAttr = Marshal.PtrToStructure<TYPEATTR>(memberAttrLease.Pointer);
                var existingPropNames = new HashSet<string>(props.Keys, StringComparer.OrdinalIgnoreCase);
                bool canReadIndexer = !indexerHasGet && !indexerHasSet;

                for (int i = 0; i < memberAttr.cFuncs; i++) {
                    using var pFuncDescLease = TypeInfoDescriptor.Function(memberInfo, i);
                    FUNCDESC funcDesc = Marshal.PtrToStructure<FUNCDESC>(pFuncDescLease.Pointer);

                    int rawParamCount = funcDesc.cParams;
                    TYPEDESC effectiveRetTdesc = funcDesc.elemdescFunc.tdesc;
                    if (isInterfaceView &&
                        funcDesc.invkind is INVOKEKIND.INVOKE_FUNC or INVOKEKIND.INVOKE_PROPERTYGET &&
                        rawParamCount > 0 &&
                        funcDesc.lprgelemdescParam != IntPtr.Zero) {
                        nint pLastElem = funcDesc.lprgelemdescParam + ((rawParamCount - 1) * Marshal.SizeOf<ELEMDESC>());
                        ELEMDESC lastParam = Marshal.PtrToStructure<ELEMDESC>(pLastElem);
                        if ((lastParam.desc.paramdesc.wParamFlags & PARAMFLAG.PARAMFLAG_FRETVAL) != 0) {
                            rawParamCount--;
                            effectiveRetTdesc = ((VarEnum)lastParam.tdesc.vt == VarEnum.VT_PTR && lastParam.tdesc.lpValue != IntPtr.Zero)
                                ? Marshal.PtrToStructure<TYPEDESC>(lastParam.tdesc.lpValue)
                                : lastParam.tdesc;
                        }
                    }

                    int effectiveParamCount = rawParamCount;
                    bool allEffectiveOptional = true;
                    bool hasOutParam = false;
                    ELEMDESC? lastEffectiveParam = null;
                    if (rawParamCount > 0 && funcDesc.lprgelemdescParam != IntPtr.Zero) {
                        int elemSize = Marshal.SizeOf<ELEMDESC>();
                        int visibleCount = 0;
                        for (int p = 0; p < rawParamCount; p++) {
                            ELEMDESC paramDesc = Marshal.PtrToStructure<ELEMDESC>(funcDesc.lprgelemdescParam + (p * elemSize));
                            PARAMFLAG paramFlags = paramDesc.desc.paramdesc.wParamFlags;
                            if ((paramFlags & PARAMFLAG.PARAMFLAG_FLCID) != 0)
                                continue;
                            visibleCount++;
                            lastEffectiveParam = paramDesc;
                            if ((paramFlags & PARAMFLAG.PARAMFLAG_FOUT) != 0) {
                                hasOutParam = true;
                                allEffectiveOptional = false;
                            }
                            else if ((paramFlags & (PARAMFLAG.PARAMFLAG_FOPT | PARAMFLAG.PARAMFLAG_FHASDEFAULT)) == 0) {
                                allEffectiveOptional = false;
                            }
                        }
                        effectiveParamCount = visibleCount;
                    }

                    string[] names = new string[funcDesc.cParams + 1];
                    memberInfo.GetNames(funcDesc.memid, names, names.Length, out int cNames);
                    string funcName = cNames > 0 ? names[0] : string.Empty;
                    if (string.IsNullOrWhiteSpace(funcName)) {
                        try { memberInfo.GetDocumentation(funcDesc.memid, out funcName, out _, out _, out _); }
                        catch { }
                    }
                    if (string.IsNullOrWhiteSpace(funcName))
                        continue;

                    bool isIndexer = !hasOutParam && (funcDesc.memid == 0 || funcName.Equals("Item", StringComparison.OrdinalIgnoreCase) || funcName.Equals("_Default", StringComparison.OrdinalIgnoreCase)) && (
                        (funcDesc.invkind == INVOKEKIND.INVOKE_PROPERTYGET && effectiveParamCount > 0) ||
                        (funcDesc.invkind is INVOKEKIND.INVOKE_PROPERTYPUT or INVOKEKIND.INVOKE_PROPERTYPUTREF && effectiveParamCount > 1) ||
                        (funcDesc.invkind == INVOKEKIND.INVOKE_FUNC && effectiveParamCount > 0)
                    );

                    if (isIndexer) {
                        if (!canReadIndexer)
                            continue;

                        int pCount = (funcDesc.invkind is INVOKEKIND.INVOKE_PROPERTYPUT or INVOKEKIND.INVOKE_PROPERTYPUTREF)
                            ? effectiveParamCount - 1
                            : effectiveParamCount;
                        if (pCount > indexerParamCount) {
                            indexerParamCount = pCount;
                        }

                        if (funcDesc.invkind is INVOKEKIND.INVOKE_PROPERTYGET or INVOKEKIND.INVOKE_FUNC) {
                            indexerHasGet = true;
                            indexerRawRet = ResolveRawTypeName(effectiveRetTdesc, memberInfo);
                            indexerWrapRet = GetCanonicalTypeName(ResolveWrapperTypeName(indexerRawRet, itemName));
                        }
                        else if (funcDesc.invkind is INVOKEKIND.INVOKE_PROPERTYPUT or INVOKEKIND.INVOKE_PROPERTYPUTREF) {
                            indexerHasSet = true;
                            indexerHasSetPut |= funcDesc.invkind == INVOKEKIND.INVOKE_PROPERTYPUT;
                            indexerHasSetRef |= funcDesc.invkind == INVOKEKIND.INVOKE_PROPERTYPUTREF;
                            if ((indexerRawRet == "object" || indexerRawRet == "ComProxy") && lastEffectiveParam is ELEMDESC lastParam) {
                                indexerRawRet = ResolveRawTypeName(lastParam.tdesc, memberInfo);
                                indexerWrapRet = GetCanonicalTypeName(ResolveWrapperTypeName(indexerRawRet, itemName));
                            }
                        }
                    }
                    else if (funcDesc.invkind == INVOKEKIND.INVOKE_PROPERTYGET) {
                        if (existingPropNames.Contains(funcName))
                            continue;

                        bool isSimpleGet = effectiveParamCount == 0 || allEffectiveOptional;
                        if (isSimpleGet) {
                            if (!props.TryGetValue(funcName, out var p)) {
                                p = new PropModel { Name = funcName, DispId = funcDesc.memid };
                                props[funcName] = p;
                            }
                            p.HasGet = true;
                            string rType = ResolveRawTypeName(effectiveRetTdesc, memberInfo);
                            p.RawType = (rType == "void") ? "object" : rType;
                        }
                        else {
                            funcs.Add(ReadMethod(memberInfo, funcDesc, funcName, names, cNames, rawParamCount, effectiveRetTdesc));
                        }
                    }
                    else if (funcDesc.invkind is INVOKEKIND.INVOKE_PROPERTYPUT or INVOKEKIND.INVOKE_PROPERTYPUTREF) {
                        if (existingPropNames.Contains(funcName))
                            continue;

                        if (!props.TryGetValue(funcName, out var p)) {
                            p = new PropModel { Name = funcName, DispId = funcDesc.memid };
                            props[funcName] = p;
                        }
                        p.HasSet = true;
                        p.HasSetPut |= funcDesc.invkind == INVOKEKIND.INVOKE_PROPERTYPUT;
                        p.IsSetRef |= funcDesc.invkind == INVOKEKIND.INVOKE_PROPERTYPUTREF;
                        if (lastEffectiveParam is ELEMDESC lastParam) {
                            string sType = ResolveRawTypeName(lastParam.tdesc, memberInfo);
                            p.RawSetType = (sType == "void") ? "object" : sType;
                            if (string.IsNullOrEmpty(p.RawType) || p.RawType == "object" || p.RawType == "ComProxy" || p.RawType == "void") {
                                p.RawType = p.RawSetType;
                            }
                        }
                    }
                    else if (funcDesc.invkind == INVOKEKIND.INVOKE_FUNC) {
                        FuncModel method = ReadMethod(memberInfo, funcDesc, funcName, names, cNames, rawParamCount, effectiveRetTdesc);
                        if (isCollection &&
                            (funcName.Equals("ItemByID", StringComparison.OrdinalIgnoreCase) ||
                             funcName.Equals("ItemByName", StringComparison.OrdinalIgnoreCase))) {
                            method.RawReturnType = itemName;
                        }
                        funcs.Add(method);
                    }
                }
            }

            ITypeInfo implSource = currentInfo;
            if (currentAttr.typekind == TYPEKIND.TKIND_DISPATCH &&
                (currentAttr.wTypeFlags & TYPEFLAGS.TYPEFLAG_FDUAL) != 0 &&
                TryGetDualCounterpart(currentInfo, out ITypeInfo? ifaceInfo) &&
                ifaceInfo != null) {
                implSource = ifaceInfo;
            }

            using var implSourceAttrLease = TypeInfoDescriptor.TypeAttributes(implSource);
            TYPEATTR implSourceAttr = Marshal.PtrToStructure<TYPEATTR>(implSourceAttrLease.Pointer);

            if (implSourceAttr.typekind == TYPEKIND.TKIND_COCLASS) {
                var secondaryImpls = new List<ITypeInfo>();
                for (int i = 0; i < implSourceAttr.cImplTypes; i++) {
                    try {
                        implSource.GetImplTypeFlags(i, out IMPLTYPEFLAGS implFlags);
                        if ((implFlags & IMPLTYPEFLAGS.IMPLTYPEFLAG_FSOURCE) != 0)
                            continue;

                        implSource.GetRefTypeOfImplType(i, out int implHref);
                        implSource.GetRefTypeInfo(implHref, out ITypeInfo baseInfo);
                        if (baseInfo == null)
                            continue;

                        if ((implFlags & IMPLTYPEFLAGS.IMPLTYPEFLAG_FDEFAULT) != 0)
                            queue.Enqueue(baseInfo);
                        else
                            secondaryImpls.Add(baseInfo);
                    }
                    catch { }
                }
                foreach (ITypeInfo secondary in secondaryImpls)
                    queue.Enqueue(secondary);
            }
            else {
                for (int i = 0; i < implSourceAttr.cImplTypes; i++) {
                    try {
                        implSource.GetRefTypeOfImplType(i, out int implHref);
                        implSource.GetRefTypeInfo(implHref, out ITypeInfo baseInfo);
                        if (baseInfo != null)
                            queue.Enqueue(baseInfo);
                    }
                    catch { }
                }
            }
        }

        for (int i = funcs.Count - 1; i >= 0; i--) {
            if (props.TryGetValue(funcs[i].Name, out var p) && p.HasGet) {
                funcs.RemoveAt(i);
            }
        }

        return new MemberModel(props, funcs, new IndexerModel(indexerHasGet, indexerHasSet, indexerHasSetPut, indexerHasSetRef,
            indexerParamCount, indexerRawRet, indexerWrapRet));
    }
}
