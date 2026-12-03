//------------------------------------------------------------------------------
// <copyright file="ComInvoker.cs" company="Piotr Filipowicz">
//     Copyright (c) 2026 Piotr Filipowicz.
//     SPDX-License-Identifier: LGPL-3.0-or-later WITH GCC-exception-3.1
//     Licensed under GNU LGPL v3 with Code Generation Exception.
// </copyright>
// <security>
//     Integrity Notice: Official commits, tags, and release artifacts of this
//     project are cryptographically signed.
// </security>
//------------------------------------------------------------------------------

#if UIA_ADAPTER_TEMPLATE
#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using UiaAdapter.ComRuntime;

namespace UiaAdapter.TemplateSyntax {
#endif

    internal static class MissingConfig {
        internal static bool ReturnMissingForMissingCollectionItem { get; set; }
        internal static ISet<int> MissingCollectionItemHResults { get; } = new HashSet<int>
        {
            unchecked((int)0x8002000B), // DISP_E_BADINDEX
            unchecked((int)0x8002802B), // TYPE_E_ELEMENTNOTFOUND
            unchecked((int)0x800401E5), // MK_E_NOOBJECT
            unchecked((int)0x80070490)  // HRESULT_FROM_WIN32(ERROR_NOT_FOUND)
        };
    }

    // =========================================================================
    // DTP DOMAIN VALUE OBJECTS
    // =========================================================================
    public readonly struct GeometricBounds : IEquatable<GeometricBounds> {
        public double Top { get; }
        public double Left { get; }
        public double Bottom { get; }
        public double Right { get; }

        public GeometricBounds(double top, double left, double bottom, double right) {
            Top = top;
            Left = left;
            Bottom = bottom;
            Right = right;
        }

        public double Height => Bottom - Top;
        public double Width => Right - Left;
        public double[] ToArray() => new double[] { Top, Left, Bottom, Right };

        public bool Equals(GeometricBounds other) =>
            Top.Equals(other.Top) &&
            Left.Equals(other.Left) &&
            Bottom.Equals(other.Bottom) &&
            Right.Equals(other.Right);

        public override bool Equals(object obj) => obj is GeometricBounds other && Equals(other);

        public override int GetHashCode() {
            unchecked {
                int hash = Top.GetHashCode();
                hash = (hash * 397) ^ Left.GetHashCode();
                hash = (hash * 397) ^ Bottom.GetHashCode();
                hash = (hash * 397) ^ Right.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(GeometricBounds left, GeometricBounds right) => left.Equals(right);
        public static bool operator !=(GeometricBounds left, GeometricBounds right) => !left.Equals(right);
    }

    public enum ComInvokeKind {
        Method = 1,
        PropertyGet = 2,
        PropertyPut = 4,
        PropertyPutRef = 8,
        PropertyGetOnly = 16
    }

    internal enum ComInvocationPath {
        Unknown,
        Early,
        Late,
        LateFallback
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct DISPPARAMS {
        public IntPtr rgvarg;
        public IntPtr rgdispidNamedArgs;
        public uint cArgs;
        public uint cNamedArgs;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct EXCEPINFO {
        public ushort wCode;
        public ushort wReserved;
        public IntPtr bstrSource;
        public IntPtr bstrDescription;
        public IntPtr bstrHelpFile;
        public uint dwHelpContext;
        public IntPtr pvReserved;
        public IntPtr pfnDeferredFillIn;
        public int scode;
    }

    // =========================================================================
    // DIRECT VTABLE INVOKER (x86 / x64, NO COMIMPORT)
    // =========================================================================
    public static unsafe class ComInvoker {
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public unsafe delegate int GetTypeInfoDelegate(IntPtr pDisp, uint iTInfo, uint lcid, IntPtr* ppTInfo);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public unsafe delegate int GetTypeAttrDelegate(IntPtr pTypeInfo, IntPtr* ppTypeAttr);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public unsafe delegate int GetFuncDescDelegate(IntPtr pTypeInfo, int index, IntPtr* ppFuncDesc);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public unsafe delegate int GetDocumentationDelegate(IntPtr pTypeInfo, int memid, IntPtr* pBstrName, IntPtr* pBstrDocString, uint* pdwHelpContext, IntPtr* pBstrHelpFile);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void ReleaseTypeAttrDelegate(IntPtr pTypeInfo, IntPtr pTypeAttr);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void ReleaseFuncDescDelegate(IntPtr pTypeInfo, IntPtr pFuncDesc);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public unsafe delegate int GetIDsOfNamesDelegate(IntPtr pDisp, Guid* riid, IntPtr* rgszNames, uint cNames, uint lcid, int* rgDispId);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public unsafe delegate int InvokeDelegate(IntPtr pDisp, int dispIdMember, Guid* riid, uint lcid, ushort wFlags, DISPPARAMS* pDispParams, void* pVarResult, EXCEPINFO* pExcepInfo, uint* puArgErr);

        public class InvocationContext {
            public const string Unknown = " [unknown]";
            public const string Early = "";
            public const string Late = " [late]";
            public const string Fallback = " [fallback]";
            public const string NotEvaluated = " [not evaluated]";
            private static readonly string[] Modes = new string[]
            {
                Unknown,
                Early,
                Late,
                Fallback,
                NotEvaluated
            };
            public static string LastPathLabel => Modes[(int)_lastInvocationPath];
        }

        [global::System.ThreadStatic]
        private static ComInvocationPath _lastInvocationPath;

        [DllImport("oleaut32.dll", PreserveSig = true)]
        public static extern int DispGetIDsOfNames(IntPtr pTypeInfo, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] rgszNames, int cNames, out int rgDispId);

        public static readonly Guid IID_NULL = Guid.Empty;
        public static readonly DISPPARAMS EmptyDispParams = new DISPPARAMS();
        public static readonly global::System.Collections.Concurrent.ConcurrentDictionary<string, global::System.Collections.Concurrent.ConcurrentDictionary<string, (int DispId, uint Lcid)>> _dispIdCache =
            new global::System.Collections.Concurrent.ConcurrentDictionary<string, global::System.Collections.Concurrent.ConcurrentDictionary<string, (int DispId, uint Lcid)>>(global::System.StringComparer.OrdinalIgnoreCase);

        public static readonly HashSet<string> _comInfrastructureMembers = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "QueryInterface", "AddRef", "Release",
            "GetTypeInfoCount", "GetTypeInfo", "GetIDsOfNames", "Invoke"
        };
        public static readonly HashSet<string> _safeDebuggerMethods = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            // __UIA_SAFE_DEBUGGER_METHODS__
        };

        private static uint GetBehaviorLcid(object target) =>
            (target as ComStub)?.ComBehavior?.Lcid ?? ComBehavior.LcidUSA;

        public static bool SelectInvocationDispId(IntPtr dispatch, object target, string name, InvokeMode mode, int knownDispId,
            bool forceLateInvoke, string typeKey, out int dispId, out uint lcid) {
            uint behaviorLcid = GetBehaviorLcid(target);
            bool bypassCache = forceLateInvoke || (target is IComBindingState bindingState && (bindingState.IsPoly || bindingState.ForceLateInvoke));
            if (!bypassCache && knownDispId != -1 && mode == InvokeMode.Early) {
                dispId = knownDispId;
                lcid = behaviorLcid;
                _lastInvocationPath = ComInvocationPath.Early;
                return true;
            }

            _lastInvocationPath = ComInvocationPath.Late;
            if (!TryResolveDispId(dispatch, name, bypassCache, typeKey, out dispId, out lcid))
                throw new COMException($"Member '{name}' was not found on the COM object ({typeKey}).", unchecked((int)0x80020003));
            lcid = behaviorLcid;
            return false;
        }

        public static IntPtr GetDispatchPointer(object comObj, out bool releaseNeeded) {
            releaseNeeded = false;
            if (comObj is IComWrapper w && w.ComPointer != IntPtr.Zero) {
                return w.ComPointer;
            }

            IntPtr pDisp = ComStubOps.GetIDispatch(comObj);
            if (pDisp != IntPtr.Zero) {
                releaseNeeded = true;
                return pDisp;
            }

            throw new InvalidOperationException("The target object does not expose a native IDispatch pointer.");
        }

        internal static ComOwnedPointer CreateInstance(Guid clsid) {
            IntPtr pUnk = IntPtr.Zero;
            Guid iidIDispatch = ComStubOps.IID_IDispatch;

            // 5 = CLSCTX_INPROC_SERVER (1) | CLSCTX_LOCAL_SERVER (4)
            int hr = ComStubOps.CoCreateInstance(&clsid, IntPtr.Zero, 5, &iidIDispatch, &pUnk);
            if (hr < 0) {
                global::System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
            }
            if (pUnk == IntPtr.Zero) {
                throw new global::System.InvalidOperationException($"CoCreateInstance returned a null pointer for CLSID '{clsid:B}'.");
            }

            return new ComOwnedPointer(pUnk);
        }

        internal static ComOwnedPointer CreateInstance(Guid clsid, string progId, bool useProgId = true) {
            if (useProgId && !string.IsNullOrWhiteSpace(progId)) {
                if (ComStubOps.CLSIDFromProgID(progId, out Guid resolvedClsid) >= 0 && resolvedClsid != Guid.Empty)
                    return CreateInstance(resolvedClsid);
                throw new global::System.InvalidOperationException($"No registered COM server found for '{progId}'.");
            }
            return CreateInstance(clsid);
        }

        public static global::UiaAdapter.ComRuntime.ComPointerLease CreateFromProgID(string progId) {
            if (ComStubOps.CLSIDFromProgID(progId, out Guid clsid) < 0) {
                throw new global::System.InvalidOperationException($"No registered COM server found for '{progId}'.");
            }

            IntPtr pUnk = IntPtr.Zero;
            Guid iidIDispatch = ComStubOps.IID_IDispatch;

            // 5 = CLSCTX_INPROC_SERVER (1) | CLSCTX_LOCAL_SERVER (4)
            int hr = ComStubOps.CoCreateInstance(&clsid, IntPtr.Zero, 5, &iidIDispatch, &pUnk);
            if (hr < 0 || pUnk == IntPtr.Zero) {
                global::System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
            }

            try { return new global::UiaAdapter.ComRuntime.ComPointerLease(pUnk); }
            finally { ComStubOps.Release(pUnk); }
        }

        public static string[] GetAllMemberNames(object comObj, bool parameterlessOnly = false) {
            if (comObj == null)
                throw new ArgumentNullException(nameof(comObj));
            if (comObj is ComProxy asComProxy)
                asComProxy.ThrowIfMissing("GetMemberNames");
            IntPtr pDispatch = GetDispatchPointer(comObj, out bool releaseNeeded);
            try {
                if (!ComStubOps.TryGetVTableFunction(pDispatch, 4, out IntPtr getTypeInfoFunction))
                    return Array.Empty<string>();
                var getTypeInfo = (delegate* unmanaged[Stdcall]<IntPtr, uint, uint, IntPtr*, int>)getTypeInfoFunction;
                IntPtr pRootTypeInfo = IntPtr.Zero;
                if (getTypeInfo(pDispatch, 0, 0, &pRootTypeInfo) != 0 || pRootTypeInfo == IntPtr.Zero)
                    return Array.Empty<string>();

                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var visitedGuids = new HashSet<Guid>();
                var typeInfoQueue = new Queue<IntPtr>();
                typeInfoQueue.Enqueue(pRootTypeInfo);

                try {
                    while (typeInfoQueue.Count > 0) {
                        IntPtr pTypeInfo = typeInfoQueue.Dequeue();
                        try {
                            if (!ComStubOps.TryGetVTableFunction(pTypeInfo, 3, out IntPtr getTypeAttrFunction) ||
                                !ComStubOps.TryGetVTableFunction(pTypeInfo, 5, out IntPtr getFuncDescFunction) ||
                                !ComStubOps.TryGetVTableFunction(pTypeInfo, 12, out IntPtr getDocumentationFunction) ||
                                !ComStubOps.TryGetVTableFunction(pTypeInfo, 19, out IntPtr releaseTypeAttrFunction) ||
                                !ComStubOps.TryGetVTableFunction(pTypeInfo, 20, out IntPtr releaseFuncDescFunction)) {
                                continue;
                            }

                            var getTypeAttr = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr*, int>)getTypeAttrFunction;
                            var getFuncDesc = (delegate* unmanaged[Stdcall]<IntPtr, int, IntPtr*, int>)getFuncDescFunction;
                            var getDocumentation = (delegate* unmanaged[Stdcall]<IntPtr, int, IntPtr*, IntPtr*, uint*, IntPtr*, int>)getDocumentationFunction;
                            var releaseTypeAttr = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr, void>)releaseTypeAttrFunction;
                            var releaseFuncDesc = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr, void>)releaseFuncDescFunction;

                            IntPtr pTypeAttr = IntPtr.Zero;
                            if (getTypeAttr(pTypeInfo, &pTypeAttr) == 0 && pTypeAttr != IntPtr.Zero) {
                                try {
                                    Guid typeGuid = *(Guid*)pTypeAttr;
                                    if (typeGuid == ComStubOps.IID_IUnknown || typeGuid == ComStubOps.IID_IDispatch)
                                        continue;
                                    if (typeGuid != Guid.Empty && !visitedGuids.Add(typeGuid))
                                        continue;

                                    int cFuncsOffset = IntPtr.Size == 8 ? 48 : 44;
                                    int cImplTypesOffset = IntPtr.Size == 8 ? 52 : 48;
                                    ushort cFuncs = *(ushort*)((byte*)pTypeAttr + cFuncsOffset);
                                    ushort cImplTypes = *(ushort*)((byte*)pTypeAttr + cImplTypesOffset);

                                    for (int i = 0; i < cFuncs; i++) {
                                        IntPtr pFuncDesc = IntPtr.Zero;
                                        if (getFuncDesc(pTypeInfo, i, &pFuncDesc) == 0 && pFuncDesc != IntPtr.Zero) {
                                            try {
                                                int memid = *(int*)pFuncDesc;
                                                bool requiresSafeMethodName = false;
                                                if (parameterlessOnly) {
                                                    int parameterDescriptorsOffset = IntPtr.Size == 8 ? 16 : 8;
                                                    int invkindOffset = IntPtr.Size == 8 ? 28 : 16;
                                                    int cParamsOffset = IntPtr.Size == 8 ? 36 : 24;
                                                    int cParamsOptOffset = IntPtr.Size == 8 ? 38 : 26;
                                                    var invokeKind = (INVOKEKIND)(*(int*)((byte*)pFuncDesc + invkindOffset));
                                                    short parameterCount = *(short*)((byte*)pFuncDesc + cParamsOffset);
                                                    short optionalParameterCount = *(short*)((byte*)pFuncDesc + cParamsOptOffset);
                                                    bool allParametersOptional = parameterCount == 0;
                                                    if (parameterCount > 0) {
                                                        IntPtr parameterDescriptors = *(IntPtr*)((byte*)pFuncDesc + parameterDescriptorsOffset);
                                                        if (parameterDescriptors != IntPtr.Zero) {
                                                            int elementDescriptorSize = IntPtr.Size == 8 ? 32 : 16;
                                                            int parameterFlagsOffset = IntPtr.Size == 8 ? 24 : 12;
                                                            allParametersOptional = true;
                                                            for (int parameterIndex = 0; parameterIndex < parameterCount; parameterIndex++) {
                                                                ushort parameterFlags = *(ushort*)((byte*)parameterDescriptors
                                                                    + parameterIndex * elementDescriptorSize
                                                                    + parameterFlagsOffset);
                                                                const ushort IgnoredParamFlags = 0x04 | 0x08; // PARAMFLAG_FLCID | PARAMFLAG_FRETVAL
                                                                if ((parameterFlags & IgnoredParamFlags) != 0)
                                                                    continue;
                                                                bool isTrailingOptionalParameter = optionalParameterCount > 0
                                                                    && parameterIndex >= parameterCount - optionalParameterCount;
                                                                const ushort OptionalOrDefaultFlags = 0x10 | 0x20;
                                                                if (!isTrailingOptionalParameter && (parameterFlags & OptionalOrDefaultFlags) == 0) {
                                                                    allParametersOptional = false;
                                                                    break;
                                                                }
                                                            }
                                                        }
                                                    }
                                                    bool canEvaluateWithoutArguments = allParametersOptional &&
                                                        (invokeKind == INVOKEKIND.INVOKE_PROPERTYGET || invokeKind == INVOKEKIND.INVOKE_FUNC);
                                                    if (!canEvaluateWithoutArguments || memid == -4)
                                                        continue;
                                                    requiresSafeMethodName = invokeKind == INVOKEKIND.INVOKE_FUNC;
                                                }
                                                IntPtr bstrName = IntPtr.Zero;
                                                if (getDocumentation(pTypeInfo, memid, &bstrName, null, null, null) == 0 && bstrName != IntPtr.Zero) {
                                                    try {
                                                        string name = ComStubOps.BstrToString(bstrName) ?? string.Empty;
                                                        if (!string.IsNullOrEmpty(name) &&
                                                            !_comInfrastructureMembers.Contains(name) &&
                                                            (!requiresSafeMethodName ||
                                                                (comObj is ComProxies && _safeDebuggerMethods.Contains(name)))) {
                                                            names.Add(name);
                                                        }
                                                    }
                                                    finally {
                                                        ComStubOps.SysFreeString(bstrName);
                                                    }
                                                }
                                            }
                                            finally {
                                                releaseFuncDesc(pTypeInfo, pFuncDesc);
                                            }
                                        }
                                    }

                                    if (cImplTypes > 0 &&
                                        ComStubOps.TryGetVTableFunction(pTypeInfo, 8, out IntPtr getRefTypeOfImplTypeFunction) &&
                                        ComStubOps.TryGetVTableFunction(pTypeInfo, 14, out IntPtr getRefTypeInfoFunction)) {
                                        var getRefTypeOfImplType = (delegate* unmanaged[Stdcall]<IntPtr, uint, uint*, int>)getRefTypeOfImplTypeFunction;
                                        var getRefTypeInfo = (delegate* unmanaged[Stdcall]<IntPtr, uint, IntPtr*, int>)getRefTypeInfoFunction;
                                        for (uint implIndex = 0; implIndex < cImplTypes; implIndex++) {
                                            uint hRef = 0;
                                            IntPtr pBaseTypeInfo = IntPtr.Zero;
                                            if (getRefTypeOfImplType(pTypeInfo, implIndex, &hRef) == 0 &&
                                                getRefTypeInfo(pTypeInfo, hRef, &pBaseTypeInfo) == 0 &&
                                                pBaseTypeInfo != IntPtr.Zero) {
                                                typeInfoQueue.Enqueue(pBaseTypeInfo);
                                            }
                                        }
                                    }
                                }
                                finally {
                                    releaseTypeAttr(pTypeInfo, pTypeAttr);
                                }
                            }
                        }
                        finally {
                            ComStubOps.Release(pTypeInfo);
                        }
                    }
                }
                finally {
                    while (typeInfoQueue.Count > 0) {
                        ComStubOps.Release(typeInfoQueue.Dequeue());
                    }
                }
                return names.ToArray();
            }
            finally {
                if (releaseNeeded && pDispatch != IntPtr.Zero)
                    ComStubOps.Release(pDispatch);
            }
        }

        public static bool TryResolveDispId(IntPtr pDispatch, string name, bool bypassCache, string typeKey, out int dispId, out uint lcid) {
            dispId = 0;
            lcid = 0;

            bool canCache = !bypassCache && !string.IsNullOrEmpty(typeKey);
            if (canCache) {
                if (_dispIdCache.TryGetValue(typeKey, out var memberMap) && memberMap.TryGetValue(name, out var cached)) {
                    dispId = cached.DispId;
                    lcid = cached.Lcid;
                    return true;
                }
            }

            if (string.IsNullOrEmpty(name)) {
                dispId = 0;
                lcid = 0;
                return true;
            }

            if (!ComStubOps.TryGetVTableFunction(pDispatch, 5, out IntPtr getIdsFunction))
                return false;
            var getIDs = (delegate* unmanaged[Stdcall]<IntPtr, Guid*, IntPtr*, uint, uint, int*, int>)getIdsFunction;

            string camelCaseName = null;
            IntPtr* rgszNames = stackalloc IntPtr[1];
            fixed (Guid* pRiid = &IID_NULL) {
                for (int nameAttempt = 0; nameAttempt < 2; nameAttempt++) {
                    string testName;
                    if (nameAttempt == 0) {
                        testName = name;
                    }
                    else {
                        if (!(name.Length > 1 && char.IsUpper(name[0])))
                            break;
                        camelCaseName = char.ToLowerInvariant(name[0]) + name.Substring(1);
                        testName = camelCaseName;
                    }

                    fixed (char* pChar = testName) {
                        rgszNames[0] = (IntPtr)pChar;

                        for (int lcidIndex = 0; lcidIndex < ComBehavior.LcidsPriority.Length; lcidIndex++) {
                            uint testLcid = ComBehavior.LcidsPriority[lcidIndex];
                            int outDispId = 0;
                            if (getIDs(pDispatch, pRiid, rgszNames, 1, testLcid, &outDispId) >= 0) {
                                dispId = outDispId;
                                lcid = testLcid;
                                if (canCache) {
                                    var map = _dispIdCache.GetOrAdd(typeKey, _ => new global::System.Collections.Concurrent.ConcurrentDictionary<string, (int DispId, uint Lcid)>(global::System.StringComparer.OrdinalIgnoreCase));
                                    map.TryAdd(name, (dispId, lcid));
                                }
                                return true;
                            }
                        }
                    }
                }
            }

            if (!ComStubOps.TryGetVTableFunction(pDispatch, 4, out IntPtr getTypeInfoFunction))
                return false;
            var getTypeInfo = (delegate* unmanaged[Stdcall]<IntPtr, uint, uint, IntPtr*, int>)getTypeInfoFunction;
            IntPtr pTypeInfo = IntPtr.Zero;
            if (getTypeInfo(pDispatch, 0, 0, &pTypeInfo) == 0 && pTypeInfo != IntPtr.Zero) {
                try {
                    string[] fallbackNames = camelCaseName != null
                        ? new string[] { name, camelCaseName }
                        : new string[] { name };
                    foreach (var testName in fallbackNames) {
                        if (DispGetIDsOfNames(pTypeInfo, new string[] { testName }, 1, out int resolvedId) >= 0) {
                            dispId = resolvedId;
                            lcid = 0;
                            if (canCache) {
                                var map = _dispIdCache.GetOrAdd(typeKey, _ => new global::System.Collections.Concurrent.ConcurrentDictionary<string, (int DispId, uint Lcid)>(global::System.StringComparer.OrdinalIgnoreCase));
                                map.TryAdd(name, (dispId, lcid));
                            }
                            return true;
                        }
                    }
                }
                finally { ComStubOps.Release(pTypeInfo); }
            }

            if (name.Equals("Item", StringComparison.OrdinalIgnoreCase)) {
                dispId = 0;
                lcid = 0;
                return true;
            }

            if (name.Equals("_NewEnum", StringComparison.OrdinalIgnoreCase)) {
                dispId = -4;
                lcid = 0;
                return true;
            }

            return false;
        }

        public static object DirectGet(object comObj, string name, InvokeMode invokeMode, int knownDispId, bool forceLateInvoke, string typeKey) {
            if (comObj == null)
                throw new ArgumentNullException(nameof(comObj));
            if (comObj is ComProxy asComProxy)
                asComProxy.ThrowIfMissing(name);
            IntPtr pDispatch = GetDispatchPointer(comObj, out bool releaseNeeded);

            try {
                string tKey = string.IsNullOrEmpty(typeKey) && comObj is ComProxy proxy ? proxy.TypeCacheKey : typeKey;
                bool usedKnownDispId = SelectInvocationDispId(pDispatch, comObj, name, invokeMode, knownDispId, forceLateInvoke, tKey, out int dispId, out uint lcid);

                if (!ComStubOps.TryGetVTableFunction(pDispatch, 6, out IntPtr invokeFunction)) {
                    throw new COMException("The IDispatch::Invoke pointer is invalid or does not point to executable memory.", unchecked((int)0x80004003));
                }
                var invoke = (delegate* unmanaged[Stdcall]<IntPtr, int, Guid*, uint, ushort, DISPPARAMS*, void*, EXCEPINFO*, uint*, int>)invokeFunction;
                int variantSize = IntPtr.Size == 8 ? 24 : 16;
                byte* pVarResult = stackalloc byte[variantSize];
                ComStubOps.VariantInit((IntPtr)pVarResult);

                DISPPARAMS dp = EmptyDispParams;
                EXCEPINFO excepInfo = default(EXCEPINFO);
                uint argErr = 0;

                fixed (Guid* pRiid = &IID_NULL) {
                    int hr = invoke(pDispatch, dispId, pRiid, lcid, 3, &dp, pVarResult, &excepInfo, &argErr);

                    if (usedKnownDispId && hr < 0) {
                        if (TryResolveDispId(pDispatch, name, bypassCache: false, tKey, out int dynamicId, out _)) {
                            if (excepInfo.bstrDescription != IntPtr.Zero)
                                ComStubOps.SysFreeString(excepInfo.bstrDescription);
                            if (excepInfo.bstrSource != IntPtr.Zero)
                                ComStubOps.SysFreeString(excepInfo.bstrSource);
                            if (excepInfo.bstrHelpFile != IntPtr.Zero)
                                ComStubOps.SysFreeString(excepInfo.bstrHelpFile);
                            excepInfo = default(EXCEPINFO);
                            argErr = 0;
                            _lastInvocationPath = ComInvocationPath.LateFallback;
                            ComStubOps.VariantClear((IntPtr)pVarResult);
                            ComStubOps.VariantInit((IntPtr)pVarResult);
                            hr = invoke(pDispatch, dynamicId, pRiid, lcid, 3, &dp, pVarResult, &excepInfo, &argErr);
                        }
                    }

                    if (hr < 0) {
                        ComStubOps.VariantClear((IntPtr)pVarResult);

                        string description = string.Empty;
                        if (excepInfo.bstrDescription != IntPtr.Zero) {
                            description = ComStubOps.BstrToString(excepInfo.bstrDescription) ?? string.Empty;
                            ComStubOps.SysFreeString(excepInfo.bstrDescription);
                        }
                        if (excepInfo.bstrSource != IntPtr.Zero)
                            ComStubOps.SysFreeString(excepInfo.bstrSource);
                        if (excepInfo.bstrHelpFile != IntPtr.Zero)
                            ComStubOps.SysFreeString(excepInfo.bstrHelpFile);

                        int realCode = excepInfo.scode != 0 ? excepInfo.scode : hr;
                        string msg = !string.IsNullOrEmpty(description)
                            ? $"COM error invoking '{name}' on '{tKey}': {description} (HRESULT: 0x{realCode:X8})"
                            : $"COM error invoking '{name}' on '{tKey}': DISP_E_EXCEPTION (HRESULT: 0x{realCode:X8})";

                        throw new global::System.Runtime.InteropServices.COMException(msg, realCode);
                    }
                }

                try { return global::UiaAdapter.ComRuntime.VariantCodec.Decode<ComProxy>(pVarResult); }
                finally { ComStubOps.VariantClear((IntPtr)pVarResult); }
            }
            finally {
                if (releaseNeeded && pDispatch != IntPtr.Zero)
                    ComStubOps.Release(pDispatch);
            }
        }

        public static object DirectInvoke(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, ComInvokeKind invokeKind, string typeKey = "", object[] args = null) {
            return DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, invokeKind, typeKey, args?.Length ?? 0, null, null, args);
        }

        internal static object DirectInvoke(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object arg0, object arg1) {
            return DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, 2, arg0, arg1, null);
        }

        private static object DirectInvokeCore(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, ComInvokeKind invokeKind, string typeKey, int rawCount, object arg0, object arg1, object[] args, ushort[] byRefSpecs = null) {
            if (comObj == null)
                throw new ArgumentNullException(nameof(comObj));
            if (comObj is ComProxy asComProxy)
                asComProxy.ThrowIfMissing(name);
            IntPtr pDispatch = GetDispatchPointer(comObj, out bool releaseNeeded);

            try {
                string tKey = string.IsNullOrEmpty(typeKey) && comObj is ComProxy proxy ? proxy.TypeCacheKey : typeKey;
                bool usedKnownDispId = SelectInvocationDispId(pDispatch, comObj, name, invokeMode, knownDispId, forceLateInvoke, tKey, out int dispId, out uint lcid);

                bool isPut = invokeKind == ComInvokeKind.PropertyPut || invokeKind == ComInvokeKind.PropertyPutRef;
                ushort flags = invokeKind switch {
                    ComInvokeKind.Method or ComInvokeKind.PropertyGet => 3,
                    ComInvokeKind.PropertyGetOnly => 2,
                    ComInvokeKind.PropertyPut => 4,
                    ComInvokeKind.PropertyPutRef => 8,
                    _ => throw new ArgumentOutOfRangeException(nameof(invokeKind), invokeKind, null)
                };

                if (!isPut && rawCount > 0) {
                    if (args != null) {
                        while (rawCount > 0 &&
                            (byRefSpecs == null || rawCount > byRefSpecs.Length || byRefSpecs[rawCount - 1] == 0) && (
                            args[rawCount - 1] == null ||
                            args[rawCount - 1] == global::System.Type.Missing ||
                            (args[rawCount - 1] is IComVariantValue v && v.IsMissing))) {
                            rawCount--;
                        }
                    }
                    else {
                        while (rawCount > 0) {
                            object tail = rawCount == 2 ? arg1 : arg0;
                            if (tail == null || tail == global::System.Type.Missing || (tail is IComVariantValue vTail && vTail.IsMissing))
                                rawCount--;
                            else
                                break;
                        }
                    }
                }
                int argCount = rawCount;

                int variantSize = IntPtr.Size == 8 ? 24 : 16;
                if (argCount > 256) {
                    throw new ArgumentOutOfRangeException(nameof(args), "A COM call can pass at most 256 arguments on the stack.");
                }
                int argumentBytes = checked(argCount * variantSize);
                byte* pStackBytes = stackalloc byte[argumentBytes];
                IntPtr pArgs = argCount == 0 ? IntPtr.Zero : (IntPtr)pStackBytes;
                for (int i = 0; i < argCount; i++)
                    ComStubOps.VariantInit(pArgs + (i * variantSize));

                int byRefPoolBytes = byRefSpecs != null ? argumentBytes : 0;
                byte* pByRefPool = stackalloc byte[byRefPoolBytes];
                for (int i = 0; i < byRefPoolBytes; i++)
                    pByRefPool[i] = 0;
                byte* pTempArrayVar = stackalloc byte[byRefSpecs != null ? variantSize : 0];

                byte* pVarResult = stackalloc byte[variantSize];
                ComStubOps.VariantInit((IntPtr)pVarResult);

                try {
                    for (int i = 0; i < argCount; i++) {
                        int argIndex = argCount - 1 - i;
                        object sourceArg = args != null ? args[argIndex] : (argIndex == 0 ? arg0 : arg1);
                        byte* slot = (byte*)pArgs + (i * variantSize);
                        ushort byRefSpec = byRefSpecs != null && argIndex < byRefSpecs.Length ? byRefSpecs[argIndex] : (ushort)0;
                        if ((byRefSpec & 0x4000) != 0) {
                            byte* buf = pByRefPool + (argIndex * variantSize);
                            bool isRefInput = (byRefSpec & 0x8000) != 0;
                            ushort wireVt = (ushort)(byRefSpec & 0x7FFF);
                            object unwrappedInput = isRefInput ? ComProxy.Unwrap(sourceArg) : null;
                            global::UiaAdapter.ComRuntime.VariantCodec.InitializeByRef(wireVt, isRefInput, unwrappedInput, buf, variantSize);
                            *(ushort*)slot = wireVt;
                            *(IntPtr*)(slot + 8) = (IntPtr)buf;
                        }
                        else {
                            object val = isPut ? ComProxy.Unwrap(sourceArg) : ComProxy.UnwrapForMethod(sourceArg);
                            global::UiaAdapter.ComRuntime.VariantCodec.Encode(val, slot);
                        }
                    }

                    int putNamedArg = -3;
                    IntPtr pNamedArgs = isPut ? (IntPtr)(&putNamedArg) : IntPtr.Zero;

                    DISPPARAMS dp = new DISPPARAMS {
                        rgvarg = pArgs,
                        rgdispidNamedArgs = pNamedArgs,
                        cArgs = (uint)argCount,
                        cNamedArgs = isPut ? 1u : 0u
                    };

                    if (!ComStubOps.TryGetVTableFunction(pDispatch, 6, out IntPtr invokeFunction)) {
                        throw new COMException("The IDispatch::Invoke pointer is invalid or does not point to executable memory.", unchecked((int)0x80004003));
                    }
                    var invoke = (delegate* unmanaged[Stdcall]<IntPtr, int, Guid*, uint, ushort, DISPPARAMS*, void*, EXCEPINFO*, uint*, int>)invokeFunction;
                    EXCEPINFO excepInfo = default(EXCEPINFO);
                    uint argErr = 0;
                    fixed (Guid* pRiid = &IID_NULL) {
                        int hr = invoke(pDispatch, dispId, pRiid, lcid, flags, &dp, pVarResult, &excepInfo, &argErr);

                        if (usedKnownDispId && hr < 0) {
                            if (TryResolveDispId(pDispatch, name, bypassCache: false, tKey, out int dynamicId, out _)) {
                                if (excepInfo.bstrDescription != IntPtr.Zero)
                                    ComStubOps.SysFreeString(excepInfo.bstrDescription);
                                if (excepInfo.bstrSource != IntPtr.Zero)
                                    ComStubOps.SysFreeString(excepInfo.bstrSource);
                                if (excepInfo.bstrHelpFile != IntPtr.Zero)
                                    ComStubOps.SysFreeString(excepInfo.bstrHelpFile);
                                excepInfo = default(EXCEPINFO);
                                argErr = 0;
                                _lastInvocationPath = ComInvocationPath.LateFallback;
                                ComStubOps.VariantClear((IntPtr)pVarResult);
                                ComStubOps.VariantInit((IntPtr)pVarResult);
                                hr = invoke(pDispatch, dynamicId, pRiid, lcid, flags, &dp, pVarResult, &excepInfo, &argErr);
                            }
                        }

                        if (hr < 0) {
                            ComStubOps.VariantClear((IntPtr)pVarResult);

                            string description = string.Empty;
                            if (excepInfo.bstrDescription != IntPtr.Zero) {
                                description = ComStubOps.BstrToString(excepInfo.bstrDescription) ?? string.Empty;
                                ComStubOps.SysFreeString(excepInfo.bstrDescription);
                            }
                            if (excepInfo.bstrSource != IntPtr.Zero)
                                ComStubOps.SysFreeString(excepInfo.bstrSource);
                            if (excepInfo.bstrHelpFile != IntPtr.Zero)
                                ComStubOps.SysFreeString(excepInfo.bstrHelpFile);

                            int realCode = excepInfo.scode != 0 ? excepInfo.scode : hr;
                            string msg = !string.IsNullOrEmpty(description)
                                ? $"COM error invoking '{name}' on '{tKey}': {description} (HRESULT: 0x{realCode:X8})"
                                : $"COM error invoking '{name}' on '{tKey}': DISP_E_EXCEPTION (HRESULT: 0x{realCode:X8})";

                            throw new global::System.Runtime.InteropServices.COMException(msg, realCode);
                        }
                    }

                    if (byRefSpecs != null && args != null) {
                        for (int argIndex = 0; argIndex < argCount; argIndex++) {
                            ushort byRefSpec = argIndex < byRefSpecs.Length ? byRefSpecs[argIndex] : (ushort)0;
                            if ((byRefSpec & 0x4000) != 0) {
                                args[argIndex] = global::UiaAdapter.ComRuntime.VariantCodec.ReadByRef<ComProxy>(
                                    (ushort)(byRefSpec & 0x7FFF),
                                    pByRefPool + (argIndex * variantSize),
                                    pTempArrayVar);
                            }
                        }
                    }

                    try { return global::UiaAdapter.ComRuntime.VariantCodec.Decode<ComProxy>(pVarResult); }
                    finally { ComStubOps.VariantClear((IntPtr)pVarResult); }
                }
                finally {
                    if (byRefSpecs != null) {
                        for (int argIndex = 0; argIndex < argCount; argIndex++) {
                            ushort byRefSpec = argIndex < byRefSpecs.Length ? byRefSpecs[argIndex] : (ushort)0;
                            if ((byRefSpec & 0x4000) != 0) {
                                global::UiaAdapter.ComRuntime.VariantCodec.ClearByRef((ushort)(byRefSpec & 0x7FFF), pByRefPool + (argIndex * variantSize));
                            }
                        }
                    }
                    if (pArgs != IntPtr.Zero) {
                        for (int i = 0; i < argCount; i++)
                            ComStubOps.VariantClear(pArgs + (i * variantSize));
                    }
                }
            }
            finally {
                if (releaseNeeded && pDispatch != IntPtr.Zero)
                    ComStubOps.Release(pDispatch);
            }
        }

        private static TWrapper ResolveWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object raw, string memberName) where TWrapper : class {
            if (raw == null)
                return ComProxy.Missing<TWrapper>();
            if (raw is ComProxy rawProxy && rawProxy.IsMissing)
                return ComProxy.Missing<TWrapper>();
            if (raw is TWrapper typed)
                return typed;
            if (typeof(TWrapper) == typeof(ComProxy))
                return (TWrapper)(object)ComObjectExtensions.ToComProxy(raw);
            var wrapped = ComObjectExtensions.As<TWrapper>(raw);
            if (wrapped == null)
                throw new InvalidCastException($"Cannot cast the COM instance returned by '{memberName}' to {typeof(TWrapper).Name}.");
            return wrapped;
        }

        public static TValue ResolveValue<TValue>(object raw, string memberName) where TValue : struct {
            if (raw == null || (raw is ComProxy rawProxy && rawProxy.IsMissing))
                return default(TValue);
            if (raw is TValue typed)
                return typed;
            Type targetType = typeof(TValue);
            if (targetType.IsEnum) {
                object underlyingVal = global::System.Convert.ChangeType(raw, Enum.GetUnderlyingType(targetType), global::System.Globalization.CultureInfo.InvariantCulture);
                return (TValue)Enum.ToObject(targetType, underlyingVal);
            }
            return (TValue)global::System.Convert.ChangeType(raw, targetType, global::System.Globalization.CultureInfo.InvariantCulture);
        }

        public static bool TryGetBlockedMessage(object comObj, out string message) {
            if (comObj is ComProxy asComProxy && !asComProxy.IsMissing && !string.IsNullOrEmpty(asComProxy._blockedMessage)) {
                message = asComProxy._blockedMessage;
                return true;
            }
            message = string.Empty;
            return false;
        }

        public static TResult ApplyInvocationContext<TResult>(TResult result, object comObj, bool forceLateInvoke) {
            if (result is ComProxy asComProxy) {
                if (asComProxy.ComBehavior == null)
                    asComProxy.AttachBehavior((comObj as ComStub)?.ComBehavior);
                asComProxy._dbgTypeInfo = InvocationContext.LastPathLabel;
                if (forceLateInvoke || (comObj is ComProxy srcProxy && srcProxy.ForceLateInvoke))
                    asComProxy.ForceLateInvoke = true;
            }
            return result;
        }

        public static TWrapper GetWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke = false, int knownDispId = -1, string typeKey = "") where TWrapper : class {
            if (TryGetBlockedMessage(comObj, out string message))
                return ComProxy.CreateBlocked<TWrapper>(message);
            return ApplyInvocationContext(ResolveWrapper<TWrapper>(DirectGet(comObj, name, invokeMode, knownDispId, forceLateInvoke, typeKey), name), comObj, forceLateInvoke);
        }

        public static TValue GetValue<TValue>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey = "") where TValue : struct {
            if (TryGetBlockedMessage(comObj, out _))
                return default(TValue);
            return ResolveValue<TValue>(DirectGet(comObj, name, invokeMode, knownDispId, forceLateInvoke, typeKey), name);
        }

        public static string GetString(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey = "") {
            if (TryGetBlockedMessage(comObj, out string message))
                return $"[{message}]";
            object raw = DirectGet(comObj, name, invokeMode, knownDispId, forceLateInvoke, typeKey);
            return raw?.ToString() ?? string.Empty;
        }

        public static object GetDynamicValue(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey = "") {
            if (TryGetBlockedMessage(comObj, out string message))
                return $"[{message}]";
            object raw = DirectGet(comObj, name, invokeMode, knownDispId, forceLateInvoke, typeKey);
            if (raw == null)
                return ApplyInvocationContext(ComProxy.Missing(), comObj, forceLateInvoke);
            if (ComStubOps.IsComObject(raw) || raw is IComWrapper)
                return ApplyInvocationContext(ComObjectExtensions.ToComProxy(raw), comObj, forceLateInvoke);
            return raw;
        }

        public static TWrapper InvokeWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) where TWrapper : class {
            if (TryGetBlockedMessage(comObj, out string message))
                return ComProxy.CreateBlocked<TWrapper>(message);
            return ApplyInvocationContext(ResolveWrapper<TWrapper>(DirectInvoke(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args), name), comObj, forceLateInvoke);
        }

        public static TWrapper InvokeCollectionItem<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) where TWrapper : class {
            try {
                return InvokeWrapper<TWrapper>(comObj, name, invokeMode, forceLateInvoke, knownDispId, typeKey, args);
            }
            catch (global::System.Runtime.InteropServices.COMException exception) when (
                MissingConfig.ReturnMissingForMissingCollectionItem && MissingConfig.MissingCollectionItemHResults.Contains(exception.HResult)) {
                return ApplyInvocationContext(ComProxy.Missing<TWrapper>(), comObj, forceLateInvoke);
            }
        }

        public static TWrapper InvokeCollectionProperty<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(
            object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) where TWrapper : class {
            try {
                if (TryGetBlockedMessage(comObj, out string message))
                    return ComProxy.CreateBlocked<TWrapper>(message);
                return ApplyInvocationContext(
                    ResolveWrapper<TWrapper>(
                        DirectInvoke(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args),
                        name),
                    comObj,
                    forceLateInvoke);
            }
            catch (global::System.Runtime.InteropServices.COMException exception) when (
                MissingConfig.ReturnMissingForMissingCollectionItem && MissingConfig.MissingCollectionItemHResults.Contains(exception.HResult)) {
                return ApplyInvocationContext(ComProxy.Missing<TWrapper>(), comObj, forceLateInvoke);
            }
        }

        public static TValue InvokeValue<TValue>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) where TValue : struct {
            if (TryGetBlockedMessage(comObj, out _))
                return default(TValue);
            return ResolveValue<TValue>(DirectInvoke(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args), name);
        }

        public static string InvokeString(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) {
            if (TryGetBlockedMessage(comObj, out string message))
                return $"[{message}]";
            object raw = DirectInvoke(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args);
            return raw?.ToString() ?? string.Empty;
        }

        public static object InvokeDynamicValue(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) {
            if (TryGetBlockedMessage(comObj, out string message))
                return $"[{message}]";
            object raw = DirectInvoke(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args);
            if (raw == null)
                return ApplyInvocationContext(ComProxy.Missing(), comObj, forceLateInvoke);
            if (ComStubOps.IsComObject(raw) || raw is IComWrapper)
                return ApplyInvocationContext(ComObjectExtensions.ToComProxy(raw), comObj, forceLateInvoke);
            return raw;
        }

        public static TWrapper InvokeWrapperByRef<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args, ushort[] byRefSpecs) where TWrapper : class {
            if (TryGetBlockedMessage(comObj, out string message))
                return ComProxy.CreateBlocked<TWrapper>(message);
            return ApplyInvocationContext(ResolveWrapper<TWrapper>(DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args?.Length ?? 0, null, null, args, byRefSpecs), name), comObj, forceLateInvoke);
        }

        public static TWrapper InvokeCollectionItemByRef<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args, ushort[] byRefSpecs) where TWrapper : class {
            try {
                return InvokeWrapperByRef<TWrapper>(comObj, name, invokeMode, forceLateInvoke, knownDispId, typeKey, args, byRefSpecs);
            }
            catch (global::System.Runtime.InteropServices.COMException exception) when (
                MissingConfig.ReturnMissingForMissingCollectionItem && MissingConfig.MissingCollectionItemHResults.Contains(exception.HResult)) {
                return ApplyInvocationContext(ComProxy.Missing<TWrapper>(), comObj, forceLateInvoke);
            }
        }

        public static TValue InvokeValueByRef<TValue>(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args, ushort[] byRefSpecs) where TValue : struct {
            if (TryGetBlockedMessage(comObj, out _))
                return default(TValue);
            return ResolveValue<TValue>(DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args?.Length ?? 0, null, null, args, byRefSpecs), name);
        }

        public static string InvokeStringByRef(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args, ushort[] byRefSpecs) {
            if (TryGetBlockedMessage(comObj, out string message))
                return $"[{message}]";
            object raw = DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args?.Length ?? 0, null, null, args, byRefSpecs);
            return raw?.ToString() ?? string.Empty;
        }

        public static object InvokeDynamicValueByRef(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args, ushort[] byRefSpecs) {
            if (TryGetBlockedMessage(comObj, out string message))
                return $"[{message}]";
            object raw = DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args?.Length ?? 0, null, null, args, byRefSpecs);
            if (raw == null)
                return ApplyInvocationContext(ComProxy.Missing(), comObj, forceLateInvoke);
            if (ComStubOps.IsComObject(raw) || raw is IComWrapper)
                return ApplyInvocationContext(ComObjectExtensions.ToComProxy(raw), comObj, forceLateInvoke);
            return raw;
        }

        public static void SetProperty<T>(object comObj, string name, InvokeMode invokeMode, T value, bool forceLateInvoke, int knownDispId, string typeKey) {
            DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.PropertyPut, typeKey, 1, value, null, null);
        }

        public static void SetIndexer(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, bool isSetRef, string typeKey, object[] args) {
            DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, isSetRef ? ComInvokeKind.PropertyPutRef : ComInvokeKind.PropertyPut, typeKey, args?.Length ?? 0, null, null, args);
        }

        public static object GetProperty(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey) => DirectGet(comObj, name, invokeMode, knownDispId, forceLateInvoke, typeKey);

        public static object GetIndexer(object comObj, object index, InvokeMode invokeMode, bool forceLateInvoke, string typeKey) {
            try {
                return DirectInvokeCore(comObj, "Item", invokeMode, forceLateInvoke, 0, ComInvokeKind.PropertyGet, typeKey, 1, index, null, null);
            }
            catch (global::System.Runtime.InteropServices.COMException exception) when (
                MissingConfig.ReturnMissingForMissingCollectionItem && MissingConfig.MissingCollectionItemHResults.Contains(exception.HResult)) {
                return ComProxy.Missing();
            }
        }

        public static void SetProperty(object comObj, string name, object value, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey) => DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.PropertyPut, typeKey, 1, value, null, null);
        public static void SetPropertyRef(object comObj, string name, object value, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey) => DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.PropertyPutRef, typeKey, 1, ComProxy.UnwrapInterface(value), null, null);
        public static object InvokeMethod(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, params object[] args) => DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, "", args?.Length ?? 0, null, null, args);
        public static object InvokeMethod(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args) => DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args?.Length ?? 0, null, null, args);
        public static object InvokeMethodByRef(object comObj, string name, InvokeMode invokeMode, bool forceLateInvoke, int knownDispId, string typeKey, object[] args, ushort[] byRefSpecs) => DirectInvokeCore(comObj, name, invokeMode, forceLateInvoke, knownDispId, ComInvokeKind.Method, typeKey, args?.Length ?? 0, null, null, args, byRefSpecs);
    }
#if UIA_ADAPTER_TEMPLATE
}
#endif
