//------------------------------------------------------------------------------
// <copyright file="BaseObjects.cs" company="Piotr Filipowicz">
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
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using UiaAdapter.ComRuntime;

namespace UiaAdapter.TemplateSyntax {
#endif

    internal sealed class ComOwnedPointer {
        internal IntPtr Pointer { get; }
        internal ComOwnedPointer(IntPtr pointer) => Pointer = pointer;
    };
       
    // =========================================================================
    // ComStub BASE CLASS (POINTER OWNERSHIP AND NATIVE AOT COM HELPERS)
    // =========================================================================
    public unsafe class ComStub : IDisposable, IComWrapper {
        public IntPtr ComPointer { get; private set; }
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public IComBehavior ComBehavior { get; private set; }
        internal InvokeMode EffectiveInvocationMode { get => ComBehavior?.InvocationMode ?? InvokeMode.Early; }
        protected ComStub(object source) {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            ComBehavior = (source as ComStub)?.ComBehavior;

            if (source is ComOwnedPointer owned) {
                ComPointer = owned.Pointer;
            }
            else if (source is IntPtr pointer) {
                if (pointer == IntPtr.Zero)
                    return;
                if (ComStubOps.QueryInterface(pointer, in ComStubOps.IID_IDispatch, out IntPtr dispatch) == 0 && dispatch != IntPtr.Zero) {
                    ComPointer = dispatch;
                }
                else {
                    ComPointer = pointer;
                    ComStubOps.AddRef(pointer);
                }
            }
            else if (source is IComWrapper wrapper) {
                if (wrapper.ComPointer != IntPtr.Zero) {
                    ComPointer = wrapper.ComPointer;
                    ComStubOps.AddRef(ComPointer);
                }
            }
            else {
                ComPointer = ComStubOps.GetIDispatch(source);
            }

            if (ComPointer != IntPtr.Zero)
                ComBehavior?.Tracker.Add(this);
        }

        internal void AttachBehavior(IComBehavior comBehavior) {
            if (comBehavior == null || ReferenceEquals(ComBehavior, comBehavior))
                return;
            if (ComBehavior != null)
                throw new InvalidOperationException("The COM wrapper is already associated with another Registry instance.");

            ComBehavior = comBehavior;
            if (ComPointer != IntPtr.Zero)
                comBehavior.Tracker.Add(this);
        }

        internal TResult InheritTracker<TResult>(TResult result) {
            if (result is ComStub stub)
                stub.AttachBehavior(ComBehavior);
            return result;
        }

        public virtual void Dispose() {
            if (ComPointer != IntPtr.Zero) {
                ComStubOps.Release(ComPointer);
                ComPointer = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }
    }

    [DebuggerDisplay("{DbgInfoOfValue(),nq}", Name = "{DbgInfoOfName(),nq}")]
    public partial class ComProxy : ComStub, IComBindingState {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly string[] DbgValueProperties = new string[] { "Name", "CommandName", "Title", "ID", "Id" };
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public object Value { get; }
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsPoly { get; set; }
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool ForceLateInvoke { get; set; }
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsLate {
            get => ForceLateInvoke;
            set => ForceLateInvoke = value;
        }
        internal string _blockedMessage;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        internal bool _nullVariant;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        internal bool _missing;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        internal string _dbgTypeInfo = ComInvoker.InvocationContext.Unknown;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        internal string TypeCacheKey => GetType().FullName ?? GetType().Name;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsMissing => _missing;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsCreated => !_missing && ComPointer != IntPtr.Zero;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]

        public DynamicComTree _DynamicDisplay => new DynamicComTree(this);
        internal virtual ComGeneratedMember[] GetDebuggerProperties() => Array.Empty<ComGeneratedMember>();
        internal virtual object ReadDebuggerProperty(int index) => throw new ArgumentOutOfRangeException(nameof(index));
        internal void ThrowIfMissing(string memberName) {
            if (_missing) {
                throw new InvalidOperationException($"Cannot access member '{memberName}' on a missing COM object of type '{GetType().Name}' (Missing).");
            }
        }

        private string DebuggerDisplay {
            get {
                if (_nullVariant)
                    return "[null]";
                if (_missing)
                    return "[nothing]";
                if (!string.IsNullOrEmpty(_blockedMessage))
                    return $"[{_blockedMessage}]";
                if (Value != null)
                    return $"{VariantDebuggerDisplay.FormatValue(Value)} [{VariantDebuggerDisplay.GetTypeName(Value)}]";
                if (this is ComProxies collection) {
                    int c = 0;
                    try {
                        if (!IsLate && collection.TryGetGeneratedCount(out int generatedCount))
                            c = generatedCount;
                        else
                            c = collection.Count;
                    }
                    catch { }
                    return $"Count = {CollectionDebuggerDisplay.FormatCount(c)}{ComInvoker.InvocationContext.LastPathLabel}";
                }
                var comName = ComObjectExtensions.GetComTypeName(this);
                return !string.IsNullOrEmpty(comName)
                    ? comName + (IsPoly ? " (Poly)" : "")
                    : $"[Pointer: 0x{ComPointer:X}]" + (IsPoly ? " (Poly)" : "");
            }
        }

        protected internal virtual string DbgInfoOfName() => GetType().Name;

        protected internal virtual string DbgInfoOfValue() {
            if (_missing || Value != null || ComPointer == IntPtr.Zero || IsLate)
                return DebuggerDisplay;

            foreach (string propertyName in DbgValueProperties) {
                if (TryGetDbgProperty(propertyName, out string actualName, out object value) &&
                    TryFormatDbgProperty(value, out string text)) {
                    return $"{actualName}: {text}";
                }
            }

            return DebuggerDisplay;
        }

        protected internal virtual string DbgInfoOfType() => _dbgTypeInfo;

        private bool TryGetDbgProperty(string propertyName, out object value) =>
            TryGetDbgProperty(propertyName, out _, out value);

        private bool TryGetDbgProperty(string propertyName, out string actualName, out object value) {
            actualName = propertyName;
            value = null;
            try {
                ComGeneratedMember[] members = GetDebuggerProperties();
                if (members.Length > 0) {
                    for (int index = 0; index < members.Length; index++) {
                        ComGeneratedMember member = members[index];
                        if (!member.Name.Equals(propertyName, global::System.StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (member.IsBlocked)
                            return false;
                        actualName = member.Name;
                        value = ReadDebuggerProperty(member.Index);
                        return true;
                    }
                    return false;
                }

                if (ComBehavior != null) {
                    value = ComInvoker.GetDynamicValue(
                        this,
                        propertyName,
                        EffectiveInvocationMode,
                        forceLateInvoke: true,
                        knownDispId: -1,
                        typeKey: string.Empty);
                    return value != null && !(value is ComProxy cp && cp.IsMissing);
                }
            }
            catch { }
            return false;
        }

        private static bool TryFormatDbgProperty(object value, out string text) {
            if (value is ComProxy asComProxy) {
                if (asComProxy.IsMissing) {
                    text = string.Empty;
                    return false;
                }
                value = asComProxy.Value;
            }

            if (value == null) {
                text = string.Empty;
                return false;
            }

            text = VariantDebuggerDisplay.FormatValue(value);
            return !string.IsNullOrWhiteSpace(text);
        }

        public static ComProxy Missing() => new ComProxy(IntPtr.Zero) { _missing = true };

        public static T Missing<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>() where T : class {
            var missing = Missing();
            if (typeof(T) == typeof(ComProxy))
                return (T)(object)missing;
            if (typeof(T) == typeof(ComProxy[]))
                return (T)(object)Array.Empty<ComProxy>();
            try {
                var result = (T)Activator.CreateInstance(typeof(T), new object[] { IntPtr.Zero });
                if (result is ComProxy asComProxy)
                    asComProxy._missing = true;
                return result;
            }
            catch (global::System.Exception ex) {
                throw new InvalidOperationException($"Cannot create a missing wrapper of type {typeof(T).FullName}.", ex);
            }
        }

        public static T CreateBlocked<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string message) where T : class {
            var dummy = new ComProxy(IntPtr.Zero) { _missing = true, _blockedMessage = message };
            try {
                var result = (T)Activator.CreateInstance(typeof(T), new object[] { dummy });
                if (result is ComProxy asComProxy) {
                    asComProxy._missing = true;
                    asComProxy._blockedMessage = message;
                }
                return result;
            }
            catch (global::System.Exception ex) {
                throw new InvalidOperationException($"Cannot create a blocked wrapper of type {typeof(T).FullName}.", ex);
            }
        }

        public ComProxy() : this(IntPtr.Zero) {
            _missing = true;
            _nullVariant = true;
        }

        public ComProxy(object comInstance) : base(comInstance) {
            Value = ComPointer == IntPtr.Zero && !(comInstance is IntPtr) && !(comInstance is ComProxy) && !(comInstance is ComOwnedPointer)
                ? comInstance
                : (comInstance as ComProxy)?.Value;
            if (comInstance is ComProxy asComProxy && !string.IsNullOrEmpty(asComProxy._blockedMessage))
                _blockedMessage = asComProxy._blockedMessage;
        }

        public static bool operator ==(ComProxy x, ComProxy y) {
            bool xMissing = ReferenceEquals(x, null) || x._missing;
            bool yMissing = ReferenceEquals(y, null) || y._missing;
            if (xMissing && yMissing)
                return true;
            if (xMissing || yMissing)
                return false;
            return ReferenceEquals(x, y) || x.ComPointer == y.ComPointer;
        }

        public static bool operator !=(ComProxy x, ComProxy y) => !(x == y);

        public override bool Equals(object obj) {
            if (ReferenceEquals(obj, null))
                return _missing;
            if (obj is ComProxy asComProxy)
                return this == asComProxy;
            return false;
        }

        public override int GetHashCode() => _missing ? 0 : ComPointer.GetHashCode();

        public string[] GetMemberNames() {
            return ComInvoker.GetAllMemberNames(this);
        }

        internal string[] GetDebuggerMemberNames() {
            return ComInvoker.GetAllMemberNames(this, parameterlessOnly: true);
        }

        [global::System.Runtime.CompilerServices.IndexerName("Indexer")]
        public object this[string propertyName] {
            get => GetProperty(propertyName);
            set => SetProperty(propertyName, value);
        }

        [global::System.Runtime.CompilerServices.IndexerName("Indexer")]
        public ComProxy this[int index] {
            get {
                return InheritTracker(ComObjectExtensions.ToComProxy(ComInvoker.GetIndexer(this, index, EffectiveInvocationMode, ForceLateInvoke, TypeCacheKey)));
            }
        }

        public ComProxy Item(object index) {
            return InheritTracker(ComObjectExtensions.ToComProxy(ComInvoker.GetIndexer(this, index, EffectiveInvocationMode, ForceLateInvoke, TypeCacheKey)));
        }

        public ComProxy Item(object row, object column) {
            return InheritTracker(ComObjectExtensions.ToComProxy(ComInvoker.DirectInvoke(this, "Item", EffectiveInvocationMode, ForceLateInvoke, -1, TypeCacheKey, row, column)));
        }

        public object GetProperty(string propertyName) {
            return InheritTracker(ComObjectExtensions.ToComProxy(ComInvoker.GetProperty(this, propertyName, EffectiveInvocationMode, ForceLateInvoke, -1, TypeCacheKey)));
        }

        public void SetProperty(string propertyName, object value) {
            ComInvoker.SetProperty(this, propertyName, value, EffectiveInvocationMode, ForceLateInvoke, -1, TypeCacheKey);
        }

        public object InvokeMethod(string methodName, params object[] args) {
            object raw = ComInvoker.InvokeMethod(this, methodName, EffectiveInvocationMode, ForceLateInvoke, -1, TypeCacheKey, args);
            if (raw == null)
                return InheritTracker(Missing());
            if (ComStubOps.IsComObject(raw) || raw is IComWrapper)
                return InheritTracker(ComObjectExtensions.ToComProxy(raw));
            return raw;
        }

        public TWrapper Wrap<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(object rawCom) where TWrapper : class {
            if (rawCom == null)
                return Missing<TWrapper>();
            bool poly = IsPoly;
            bool forceLateInvoke = ForceLateInvoke;
            if (rawCom is TWrapper existing) {
                InheritTracker(existing);
                if (poly && existing is ComProxy cpExisting) { cpExisting.IsPoly = true; }
                if (forceLateInvoke && existing is ComProxy cpExistingForcedLate) { cpExistingForcedLate.ForceLateInvoke = true; }
                return existing;
            }
            var res = ComObjectExtensions.As<TWrapper>(rawCom);
            InheritTracker(res);
            if (poly && res is ComProxy asComProxyResult) { asComProxyResult.IsPoly = true; }
            if (forceLateInvoke && res is ComProxy forcedLateProxy) { forcedLateProxy.ForceLateInvoke = true; }
            return res;
        }

        public override string ToString() {
            if (_missing)
                return string.Empty;
            if (Value != null)
                return Value.ToString() ?? string.Empty;
            return $"[COM: 0x{ComPointer:X}]";
        }

        public static implicit operator GeometricBounds(ComProxy comProxy) {
            if (comProxy == null || comProxy.IsMissing)
                throw new InvalidOperationException("Cannot convert a missing ComProxy object to GeometricBounds.");
            if (comProxy.Value is Array arr && arr.Length >= 4) {
                double top = global::System.Convert.ToDouble(arr.GetValue(0), global::System.Globalization.CultureInfo.InvariantCulture);
                double left = global::System.Convert.ToDouble(arr.GetValue(1), global::System.Globalization.CultureInfo.InvariantCulture);
                double bottom = global::System.Convert.ToDouble(arr.GetValue(2), global::System.Globalization.CultureInfo.InvariantCulture);
                double right = global::System.Convert.ToDouble(arr.GetValue(3), global::System.Globalization.CultureInfo.InvariantCulture);
                return new GeometricBounds(top, left, bottom, right);
            }
            throw new InvalidCastException("The native COM array does not contain the four coordinates required by GeometricBounds.");
        }

        public static implicit operator ComProxy(GeometricBounds bounds) => new ComProxy(bounds.ToArray());
        public static implicit operator string(ComProxy comProxy) => (comProxy == null || comProxy.IsMissing) ? string.Empty : comProxy.ToString();
        public static implicit operator int(ComProxy comProxy) => comProxy?.Value is int i ? i : global::System.Convert.ToInt32(comProxy?.Value);
        public static implicit operator double(ComProxy comProxy) => comProxy?.Value is double d ? d : global::System.Convert.ToDouble(comProxy?.Value, global::System.Globalization.CultureInfo.InvariantCulture);
        public static implicit operator bool(ComProxy comProxy) => comProxy?.Value is bool b ? b : global::System.Convert.ToBoolean(comProxy?.Value);

        public static implicit operator ComProxy(string[] values) => new ComProxy(values ?? Array.Empty<string>());
        public static implicit operator ComProxy(object[] values) => new ComProxy(values ?? Array.Empty<object>());
        public static implicit operator ComProxy(double[] values) => new ComProxy(values ?? Array.Empty<double>());
        public static implicit operator ComProxy(int[] values) => new ComProxy(values ?? Array.Empty<int>());

        public static implicit operator string[](ComProxy comProxy) {
            if (comProxy == null || comProxy.IsMissing)
                return Array.Empty<string>();
            if (comProxy.Value is string[] strArr)
                return strArr;
            if (comProxy.Value is Array arr) {
                var result = new string[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                    result[i] = arr.GetValue(i)?.ToString() ?? string.Empty;
                return result;
            }
            return Array.Empty<string>();
        }

        public static implicit operator double[](ComProxy comProxy) {
            if (comProxy == null || comProxy.IsMissing)
                return Array.Empty<double>();
            if (comProxy.Value is double[] dblArr)
                return dblArr;
            if (comProxy.Value is Array arr) {
                var result = new double[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                    result[i] = global::System.Convert.ToDouble(arr.GetValue(i), global::System.Globalization.CultureInfo.InvariantCulture);
                return result;
            }
            return Array.Empty<double>();
        }

        public static implicit operator ComProxy(string value) => new ComProxy(value ?? string.Empty);
        public static implicit operator ComProxy(int value) => new ComProxy(value);
        public static implicit operator ComProxy(bool value) => new ComProxy(value);

        public static object Unwrap(object value) {
            if (value == null)
                return null;
            if (value is global::System.Runtime.CompilerServices.IUnion union)
                return Unwrap(union.Value);
            if (value is ComProxy asComProxy) {
                if (asComProxy.IsMissing)
                    return null;
                if (asComProxy.Value != null)
                    return Unwrap(asComProxy.Value);
                return asComProxy.ComPointer != IntPtr.Zero ? (object)asComProxy.ComPointer : null;
            }
            if (value is IComWrapper wrapper)
                return wrapper.ComPointer != IntPtr.Zero ? (object)wrapper.ComPointer : null;
            if (value is global::System.Enum e)
                return global::System.Convert.ToInt32(e);
            return value;
        }

        public static object UnwrapForMethod(object value) => Unwrap(value) ?? global::System.Type.Missing;

        internal static object UnwrapUnion<TUnion>(TUnion union)
            where TUnion : struct, global::System.Runtime.CompilerServices.IUnion => UnwrapForMethod(union.Value);

        public static object UnwrapInterface(object value) => Unwrap(value) ?? ComNullDispatch.Instance;

        protected TValue GetValue<TValue>(string name, int knownDispId) where TValue : struct {
            return ComInvoker.GetValue<TValue>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected TValue InvokeValue<TValue>(string name, int knownDispId, params object[] args) where TValue : struct {
            return ComInvoker.InvokeValue<TValue>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected TWrapper GetWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(string name, int knownDispId) where TWrapper : class {
            return ComInvoker.GetWrapper<TWrapper>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected TWrapper InvokeWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(string name, int knownDispId, params object[] args) where TWrapper : class {
            return ComInvoker.InvokeWrapper<TWrapper>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected TWrapper InvokeCollectionItem<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(string name, int knownDispId, params object[] args) where TWrapper : class {
            return ComInvoker.InvokeCollectionItem<TWrapper>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected TWrapper InvokeCollectionProperty<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(string name, int knownDispId, params object[] args) where TWrapper : class {
            return ComInvoker.InvokeCollectionProperty<TWrapper>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected string GetString(string name, int knownDispId) {
            return ComInvoker.GetString(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected string InvokeString(string name, int knownDispId, params object[] args) {
            return ComInvoker.InvokeString(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected object GetDynamicValue(string name, int knownDispId) {
            return ComInvoker.GetDynamicValue(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected object InvokeDynamicValue(string name, int knownDispId, params object[] args) {
            return ComInvoker.InvokeDynamicValue(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected T[] InvokeArray<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string name, int knownDispId, params object[] args) {
            return UnwrapOutArray<T>(ComInvoker.InvokeDynamicValue(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args), name);
        }

        private static object UnwrapUnionValue<TValue>(TValue value) {
            object current = value;
            while (current is global::System.Runtime.CompilerServices.IUnion union)
                current = union.Value;
            return current;
        }

        protected void Set<TValue>(string name, TValue value, int knownDispId) {
            object unwrapped = UnwrapUnionValue(value);
            ComInvoker.SetProperty(this, name, EffectiveInvocationMode, unwrapped, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected void SetRef<TValue>(string name, TValue value, int knownDispId) {
            object unwrapped = UnwrapUnionValue(value);
            ComInvoker.SetPropertyRef(this, name, unwrapped, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected void SetAuto<TValue>(string name, TValue value, int knownDispId) {
            object unwrapped = UnwrapUnionValue(value);
            bool isComReference = unwrapped is IComWrapper wrapper && wrapper.ComPointer != IntPtr.Zero;
            if (isComReference)
                ComInvoker.SetPropertyRef(this, name, unwrapped, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey);
            else
                ComInvoker.SetProperty(this, name, EffectiveInvocationMode, unwrapped, ForceLateInvoke, knownDispId, TypeCacheKey);
        }

        protected void SetIndexer<TValue>(string name, TValue value, int knownDispId, bool supportsPut, bool supportsPutRef, params object[] indices) {
            object[] args = new object[indices.Length + 1];
            for (int i = 0; i < indices.Length; i++)
                args[i] = indices[i] ?? global::System.Type.Missing;
            object unwrapped = UnwrapUnionValue(value);
            bool isComReference = unwrapped is IComWrapper wrapper && wrapper.ComPointer != IntPtr.Zero;
            bool isSetRef = supportsPutRef && (!supportsPut || isComReference);
            args[args.Length - 1] = isSetRef ? UnwrapInterface(unwrapped) : unwrapped;
            ComInvoker.SetIndexer(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, isSetRef, TypeCacheKey, args);
        }

        protected void InvokeVoid(string name, int knownDispId, params object[] args) {
            ComInvoker.InvokeMethod(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args);
        }

        protected TValue InvokeValueByRef<TValue>(string name, int knownDispId, object[] args, ushort[] byRefSpecs) where TValue : struct {
            return ComInvoker.InvokeValueByRef<TValue>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs);
        }

        protected TWrapper InvokeWrapperByRef<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(string name, int knownDispId, object[] args, ushort[] byRefSpecs) where TWrapper : class {
            return ComInvoker.InvokeWrapperByRef<TWrapper>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs);
        }

        protected TWrapper InvokeCollectionItemByRef<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(string name, int knownDispId, object[] args, ushort[] byRefSpecs) where TWrapper : class {
            return ComInvoker.InvokeCollectionItemByRef<TWrapper>(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs);
        }

        protected string InvokeStringByRef(string name, int knownDispId, object[] args, ushort[] byRefSpecs) {
            return ComInvoker.InvokeStringByRef(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs);
        }

        protected object InvokeDynamicValueByRef(string name, int knownDispId, object[] args, ushort[] byRefSpecs) {
            return ComInvoker.InvokeDynamicValueByRef(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs);
        }

        protected T[] InvokeArrayByRef<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string name, int knownDispId, object[] args, ushort[] byRefSpecs) {
            return UnwrapOutArray<T>(ComInvoker.InvokeDynamicValueByRef(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs), name);
        }

        protected void InvokeVoidByRef(string name, int knownDispId, object[] args, ushort[] byRefSpecs) {
            ComInvoker.InvokeMethodByRef(this, name, EffectiveInvocationMode, ForceLateInvoke, knownDispId, TypeCacheKey, args, byRefSpecs);
        }

        protected TUnion GetUnion<TUnion>(string name, int knownDispId, Func<ComProxy, object, TUnion> converter)
         where TUnion : struct, global::System.Runtime.CompilerServices.IUnion =>
         UnwrapOutUnion(GetDynamicValue(name, knownDispId), name, converter);

        protected TUnion InvokeUnion<TUnion>(string name, int knownDispId, Func<ComProxy, object, TUnion> converter, params object[] args)
            where TUnion : struct, global::System.Runtime.CompilerServices.IUnion =>
            UnwrapOutUnion(InvokeDynamicValue(name, knownDispId, args), name, converter);

        protected TUnion InvokeUnionByRef<TUnion>(string name, int knownDispId, Func<ComProxy, object, TUnion> converter, object[] args, ushort[] byRefSpecs)
            where TUnion : struct, global::System.Runtime.CompilerServices.IUnion =>
            UnwrapOutUnion(InvokeDynamicValueByRef(name, knownDispId, args, byRefSpecs), name, converter);

        internal TUnion UnwrapOutUnion<TUnion>(object raw, string name, Func<ComProxy, object, TUnion> converter)
            where TUnion : struct, global::System.Runtime.CompilerServices.IUnion {
            if (raw == null || (raw is ComProxy cp && cp.IsMissing))
                return default;
            if (raw is ComProxy cpWithValue && cpWithValue.Value != null)
                raw = cpWithValue.Value;
            return converter(this, raw);
        }

        internal static bool TryConvertUnionEnum<TEnum>(object raw, out TEnum result) where TEnum : struct, global::System.Enum {
            result = default;
            if (raw is TEnum typed) {
                result = typed;
                return true;
            }
            if (!(raw is sbyte or byte or short or ushort or int or uint or long or ulong))
                return false;
            try {
                object underlying = global::System.Convert.ChangeType(
                    raw,
                    Enum.GetUnderlyingType(typeof(TEnum)),
                    global::System.Globalization.CultureInfo.InvariantCulture);
                result = (TEnum)Enum.ToObject(typeof(TEnum), underlying);
                return true;
            }
            catch {
                return false;
            }
        }

        internal static bool TryConvertUnionNumeric<TValue>(object raw, out TValue result) where TValue : struct {
            result = default;
            if (!(raw is sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal))
                return false;
            try {
                result = (TValue)global::System.Convert.ChangeType(raw, typeof(TValue), global::System.Globalization.CultureInfo.InvariantCulture);
                return true;
            }
            catch {
                return false;
            }
        }

        internal bool TryUnwrapOutArray<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TElement>(
            object raw, string name, out TElement[] result) {
            result = null;
            if (!(raw is Array || (raw is ComProxy cp && cp.Value is Array)))
                return false;
            try {
                result = UnwrapOutArray<TElement>(raw, name);
                return true;
            }
            catch {
                return false;
            }
        }

        internal static bool TryConvertUnionMatrix<TElement>(object raw, out TElement[,] result) {
            result = null;
            if (raw is TElement[,] typed) {
                result = typed;
                return true;
            }
            if (!(raw is Array array) || array.Rank != 2)
                return false;

            int rowLower = array.GetLowerBound(0);
            int colLower = array.GetLowerBound(1);
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            var converted = new TElement[rows, cols];
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    object item = array.GetValue(rowLower + r, colLower + c);
                    if (item == null || item is DBNull) {
                        converted[r, c] = default;
                    }
                    else if (item is TElement typedItem) {
                        converted[r, c] = typedItem;
                    }
                    else if (typeof(TElement) == typeof(string)) {
                        converted[r, c] = (TElement)(object)(item is ComProxy cp ? (cp.IsMissing ? string.Empty : cp.ToString()) : item.ToString() ?? string.Empty);
                    }
                    else if (typeof(TElement) == typeof(object)) {
                        converted[r, c] = (TElement)item;
                    }
                    else if (typeof(TElement).IsValueType) {
                        try {
                            object scalar = item is ComProxy scalarCp ? scalarCp.Value : item;
                            if (scalar == null)
                                return false;
                            converted[r, c] = typeof(TElement).IsEnum
                                ? (TElement)Enum.ToObject(typeof(TElement), global::System.Convert.ChangeType(scalar, Enum.GetUnderlyingType(typeof(TElement)), global::System.Globalization.CultureInfo.InvariantCulture))
                                : (TElement)global::System.Convert.ChangeType(scalar, typeof(TElement), global::System.Globalization.CultureInfo.InvariantCulture);
                        }
                        catch {
                            return false;
                        }
                    }
                    else {
                        return false;
                    }
                }
            }
            result = converted;
            return true;
        }
        
        protected object UnwrapOutDynamic(object raw) {
            if (raw == null)
                return InheritTracker(Missing());
            if (raw is ComPointerLease || ComStubOps.IsComObject(raw) || raw is IComWrapper) {
                var proxy = InheritTracker(ComObjectExtensions.ToComProxy(raw));
                if (ForceLateInvoke)
                    proxy.ForceLateInvoke = true;
                return proxy;
            }
            if (raw is ComProxy cp) {
                InheritTracker(cp);
                if (ForceLateInvoke)
                    cp.ForceLateInvoke = true;
            }
            return raw;
        }

        protected string UnwrapOutString(object raw) => raw?.ToString() ?? string.Empty;

        protected TValue UnwrapOutValue<TValue>(object raw, string name) where TValue : struct {
            return ComInvoker.ResolveValue<TValue>(raw, name);
        }

        protected T[] UnwrapOutArray<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(object value, string name) {
            if (value == null || (value is ComProxy cp && cp.IsMissing))
                return Array.Empty<T>();
            if (value is ComProxy cpWithArray && cpWithArray.Value is Array innerArray)
                value = innerArray;
            if (value is T[] typedArray)
                return typedArray;
            if (value is Array array) {
                T[] result = new T[array.Length];
                for (int index = 0; index < array.Length; index++) {
                    object element = array.GetValue(index);
                    if (element == null || element is DBNull) {
                        result[index] = typeof(T) == typeof(ComProxy)
                            ? (T)(object)InheritTracker(Missing())
                            : default;
                    }
                    else if (element is T typedElement) {
                        result[index] = typedElement;
                    }
                    else if (typeof(T) == typeof(ComProxy) || typeof(T) == typeof(object)) {
                        result[index] = (T)UnwrapOutDynamic(element);
                    }
                    else if (typeof(T) == typeof(string)) {
                        result[index] = (T)(object)(element is ComProxy elemCp ? (elemCp.IsMissing ? string.Empty : elemCp.ToString()) : element.ToString() ?? string.Empty);
                    }
                    else if (typeof(T).IsValueType) {
                        object rawVal = element is ComProxy scalarCp ? scalarCp.Value : element;
                        result[index] = typeof(T).IsEnum
                            ? (T)Enum.ToObject(typeof(T), global::System.Convert.ToInt32(rawVal, global::System.Globalization.CultureInfo.InvariantCulture))
                            : (T)global::System.Convert.ChangeType(rawVal, typeof(T), global::System.Globalization.CultureInfo.InvariantCulture);
                    }
                    else if (element is ComPointerLease || ComStubOps.IsComObject(element) || element is IComWrapper) {
                        result[index] = InheritTracker((T)ComObjectExtensions.As(typeof(T), element));
                    }
                    else {
                        result[index] = (T)element;
                    }
                }
                return result;
            }
            throw new InvalidCastException($"The result of {name} is not an array of type {typeof(T).Name}[].");
        }
    }

    [DebuggerTypeProxy(typeof(ComProxiesDebugView<>))]
    [DebuggerDisplay("{DbgInfoOfValue(),nq}", Name = "{DbgInfoOfName(),nq}")]
    public class ComProxies<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TItem> : ComProxies, IEnumerable<TItem> where TItem : class {
        public ComProxies(object comInstance) : base(comInstance) { }

        // __UIA_TYPED_COLLECTION_MEMBERS_BEGIN__
        [global::System.Runtime.CompilerServices.IndexerName("Indexer")]
        public TItem this[object index] {
            get {
                var raw = ComInvoker.GetIndexer(this, index, EffectiveInvocationMode, ForceLateInvoke, TypeCacheKey);
                if (typeof(TItem) == typeof(string)) {
                    return (TItem)(object)(raw?.ToString() ?? string.Empty);
                }
                var item = ComObjectExtensions.As<TItem>(raw);
                InheritTracker(item);
                if (ForceLateInvoke && item is ComProxy asComProxy) { asComProxy.ForceLateInvoke = true; }
                return item;
            }
        }

        [global::System.Runtime.CompilerServices.IndexerName("Indexer")]
        public new TItem this[int index] => this[(object)index];

        [global::System.Runtime.CompilerServices.IndexerName("Indexer")]
        public new TItem this[string name] => this[(object)name];

        [global::System.Runtime.CompilerServices.IndexerName("Indexer")]
        public TItem this[object row, object column] {
            get {
                var raw = ComInvoker.DirectInvoke(this, "Item", EffectiveInvocationMode, ForceLateInvoke, 0, TypeCacheKey, row, column);
                if (typeof(TItem) == typeof(string)) {
                    return (TItem)(object)(raw?.ToString() ?? string.Empty);
                }
                var item = ComObjectExtensions.As<TItem>(raw);
                InheritTracker(item);
                if (ForceLateInvoke && item is ComProxy asComProxy) { asComProxy.ForceLateInvoke = true; }
                return item;
            }
        }

        public new TItem Item(object index) => this[index];

        public new TItem Item(object row, object column) => this[row, column];

        public bool TryGetValue(object index, out TItem item) {
            if (_missing) { item = default(TItem); return false; }
            try { item = this[index]; return true; }
            catch { item = default(TItem); return false; }
        }

        public bool Exists(object index) {
            if (_missing)
                return false;
            try { var _ = this[index]; return true; }
            catch { return false; }
        }

        internal override object WrapCollectionItem(object rawItem) {
            if (rawItem == null || (rawItem is ComProxy rawProxy && rawProxy.IsMissing))
                return ComProxy.Missing<TItem>();
            if (typeof(TItem) == typeof(string))
                return rawItem.ToString() ?? string.Empty;
            var item = ComObjectExtensions.As<TItem>(rawItem);
            InheritTracker(item);
            if (ForceLateInvoke && item is ComProxy asComProxy) { asComProxy.ForceLateInvoke = true; }
            return item;
        }

        public new IEnumerator<TItem> GetEnumerator() {
            object rawEnum = null;
            try { rawEnum = ComInvoker.DirectInvoke(this, "_NewEnum", EffectiveInvocationMode, ForceLateInvoke, -4, ComInvokeKind.PropertyGet, TypeCacheKey, null); }
            catch (global::System.Runtime.InteropServices.COMException) when (!IsMissing) { }

            int fetchedCount = 0;
            if (rawEnum is ComPointerLease enumLease) {
                IntPtr pEnumVariant = IntPtr.Zero;
                try {
                    if (ComStubOps.QueryInterface(enumLease.ComPointer, in ComStubOps.IID_IEnumVARIANT, out pEnumVariant) < 0)
                        pEnumVariant = IntPtr.Zero;
                    while (pEnumVariant != IntPtr.Zero && ComStubOps.TryEnumVariantNext<ComProxy>(pEnumVariant, out object rawItem)) {
                        TItem item = default(TItem);
                        if (typeof(TItem) == typeof(string)) {
                            item = (TItem)(object)(rawItem?.ToString() ?? string.Empty);
                            if (rawItem is IDisposable rawDisposable)
                                rawDisposable.Dispose();
                        }
                        else if (rawItem != null) {
                            item = ComObjectExtensions.As<TItem>(rawItem);
                            InheritTracker(item);
                            if (ForceLateInvoke && item is ComProxy asComProxy) { asComProxy.ForceLateInvoke = true; }
                            if (rawItem is ComProxy rawProxy && !ReferenceEquals(rawProxy, item) && rawProxy.ComBehavior == null)
                                rawProxy.Dispose();
                        }

                        if (item != null) {
                            fetchedCount++;
                            yield return item;
                        }
                    }
                }
                finally {
                    if (pEnumVariant != IntPtr.Zero)
                        ComStubOps.Release(pEnumVariant);
                    enumLease.Dispose();
                }
            }

            if (fetchedCount == 0) {
                int count = (!ForceLateInvoke && TryGetGeneratedCount(out int generatedCount)) ? generatedCount : Count;
                for (int i = 1; i <= count; i++) {
                    TItem item = this[i];
                    if (item != null)
                        yield return item;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        // __UIA_TYPED_COLLECTION_MEMBERS_END__
    }

    internal static class VariantDebuggerDisplay {
        internal static string FormatValue(object value) {
            if (value is string text)
                return $"\"{text}\"";
            if (value is char character)
                return $"'{character}'";
            if (value is float fNumber)
                return fNumber.ToString("R", global::System.Globalization.CultureInfo.InvariantCulture);
            if (value is double dNumber)
                return dNumber.ToString("R", global::System.Globalization.CultureInfo.InvariantCulture);
            if (value is decimal decNumber)
                return decNumber.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
            if (value is DateTime dateTime)
                return dateTime.ToString("O", global::System.Globalization.CultureInfo.InvariantCulture);
            if (value is Array array)
                return $"{{{GetTypeName(array.GetType().GetElementType())}[{array.Length}]}}";
            return global::System.Convert.ToString(value, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
        }

        internal static string GetTypeName(object value) => value switch {
            null => "null",
            string => "string",
            int => "int",
            bool => "bool",
            double => "double",
            long => "long",
            decimal => "decimal",
            byte => "byte",
            char => "char",
            float => "float",
            short => "short",
            uint => "uint",
            ulong => "ulong",
            ushort => "ushort",
            sbyte => "sbyte",
            DateTime => "DateTime",
            _ => GetTypeName(value.GetType()) // tu trafią np. tablice i własne klasy
        };

        private static string GetTypeName(global::System.Type type) {
            if (type == null)
                return "null";
            if (type == typeof(string))
                return "string";
            if (type == typeof(bool))
                return "bool";
            if (type == typeof(byte))
                return "byte";
            if (type == typeof(sbyte))
                return "sbyte";
            if (type == typeof(short))
                return "short";
            if (type == typeof(ushort))
                return "ushort";
            if (type == typeof(int))
                return "int";
            if (type == typeof(uint))
                return "uint";
            if (type == typeof(long))
                return "long";
            if (type == typeof(ulong))
                return "ulong";
            if (type == typeof(float))
                return "float";
            if (type == typeof(double))
                return "double";
            if (type == typeof(decimal))
                return "decimal";
            if (type == typeof(char))
                return "char";
            if (type == typeof(DateTime))
                return "DateTime";
            if (type.IsArray)
                return $"{GetTypeName(type.GetElementType())}[]";
            return type.FullName ?? type.Name;
        }
    }

    internal readonly struct ComGeneratedMember : IEquatable<ComGeneratedMember> {
        public string Name { get; }
        public string ComName { get; }
        public int DispId { get; }
        public bool IsBlocked { get; }
        public int Index { get; }

        public ComGeneratedMember(string name, string comName, int dispId, bool isBlocked, int index) {
            Name = name;
            ComName = comName;
            DispId = dispId;
            IsBlocked = isBlocked;
            Index = index;
        }

        public bool Equals(ComGeneratedMember other) =>
            string.Equals(Name, other.Name, StringComparison.Ordinal) &&
            string.Equals(ComName, other.ComName, StringComparison.Ordinal) &&
            DispId == other.DispId &&
            IsBlocked == other.IsBlocked &&
            Index == other.Index;

        public override bool Equals(object obj) => obj is ComGeneratedMember other && Equals(other);

        public override int GetHashCode() {
            unchecked {
                int hash = Name != null ? Name.GetHashCode() : 0;
                hash = (hash * 397) ^ (ComName != null ? ComName.GetHashCode() : 0);
                hash = (hash * 397) ^ DispId;
                hash = (hash * 397) ^ IsBlocked.GetHashCode();
                hash = (hash * 397) ^ Index;
                return hash;
            }
        }

        public static bool operator ==(ComGeneratedMember left, ComGeneratedMember right) => left.Equals(right);
        public static bool operator !=(ComGeneratedMember left, ComGeneratedMember right) => !left.Equals(right);
    }

    internal sealed class ComProxyDebugView {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComProxy _target;

        public ComProxyDebugView(ComProxy target) => _target = target;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsCreated => _target != null && _target.IsCreated;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsMissing => _target == null || _target.IsMissing;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsPoly => _target != null && _target.IsPoly;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool ForceLateInvoke => _target != null && _target.ForceLateInvoke;
        public DynamicComTree _DynamicDisplay => _target._DynamicDisplay;

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Properties => CreateGeneratedPropertyNodes(_target);

        internal static object[] CreateGeneratedPropertyNodes(ComProxy target) {
            if (target == null || target.IsMissing || target.ComPointer == IntPtr.Zero)
                return Array.Empty<object>();

            ComGeneratedMember[] members = target.GetDebuggerProperties();
            Array.Sort(members, (left, right) => global::System.StringComparer.OrdinalIgnoreCase.Compare(left.Name, right.Name));
            var nodes = new object[members.Length];
            for (int index = 0; index < members.Length; index++) {
                var node = new ComGeneratedPropertyNode(target, members[index]);
                object val = node.Value;
                nodes[index] = ComCollectionItemNode.IsScalar(val)
                    ? (object)new ComGeneratedScalarPropertyNode(node.Name, val, node.TypeName)
                    : node;
            }
            return nodes;
        }

        internal static bool IsEmptyCollection(ComProxy target, bool forceLateInvoke, out int count) {
            count = 0;
            if (!(target is ComProxies collection) || collection.IsMissing || collection.ComPointer == IntPtr.Zero)
                return false;

            try {
                if (forceLateInvoke) {
                    if (collection.ComBehavior == null)
                        return false;
                    object rawCount = ComInvoker.GetDynamicValue(
                        collection,
                        "Count",
                        collection.EffectiveInvocationMode,
                        forceLateInvoke: true,
                        knownDispId: -1,
                        typeKey: string.Empty);
                    count = global::System.Convert.ToInt32(rawCount, global::System.Globalization.CultureInfo.InvariantCulture);
                }
                else {
                    if (!collection.TryGetGeneratedCount(out count))
                        count = collection.Count;
                }

                return count <= 0;
            }
            catch {
                return false;
            }
        }
    }

    [DebuggerDisplay("{_value}", Name = "{_name,nq}", Type = "{_typeName,nq}")]
    internal sealed class ComGeneratedScalarPropertyNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _name;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly object _value;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _typeName;

        public ComGeneratedScalarPropertyNode(string name, object value, string typeName) {
            _name = name;
            _value = value;
            _typeName = typeName;
        }
    }

    [DebuggerDisplay("{Value}", Name = "{Name,nq}", Type = "{TypeName,nq}")]
    internal sealed class ComGeneratedPropertyNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComProxy _target;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComGeneratedMember _member;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private bool _evaluated;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private object _value;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private string _invoking = ComInvoker.InvocationContext.Unknown;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string Name => _member.Name;

        public ComGeneratedPropertyNode(ComProxy target, ComGeneratedMember member) {
            _target = target;
            _member = member;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object Value {
            get {
                Evaluate();
                return _value;
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string TypeName {
            get {
                Evaluate();
                return $"{GetDebuggerTypeName(_value)}{DbgInfoOfType()}";
            }
        }

        private string DbgInfoOfType() => _value is ComProxy asComProxy ? asComProxy.DbgInfoOfType() : _invoking;

        private void Evaluate() {
            if (_evaluated)
                return;
            _evaluated = true;

            if (_member.IsBlocked) {
                _value = "[Property excluded from automatic debugger evaluation]";
                _invoking = " [not evaluated]";
                return;
            }

            try {
                _value = _target.ReadDebuggerProperty(_member.Index);
                _invoking = ComInvoker.InvocationContext.LastPathLabel;
                if (_value is ComProxy asComProxy) {
                    asComProxy._dbgTypeInfo = _invoking;
                    if (_target.ForceLateInvoke)
                        asComProxy.ForceLateInvoke = true;
                }
            }
            catch {
                _invoking = ComInvoker.InvocationContext.LastPathLabel;
                var fallback = ComProxy.Missing();
                fallback._blockedMessage = "Unavailable in the debugger preview";
                fallback._dbgTypeInfo = _invoking;
                _value = fallback;
            }
        }

        internal static string GetDebuggerTypeName<T>(T value) => value switch {
            null => "object",
            string => "string",
            int => "int",
            bool => "bool",
            double => "double",
            long => "long",
            decimal => "decimal",
            byte => "byte",
            char => "char",
            float => "float",
            short => "short",
            uint => "uint",
            ulong => "ulong",
            ushort => "ushort",
            sbyte => "sbyte",
            _ => GetFallbackName(default(T) is not null ? typeof(T) : value.GetType())
        };

        private static string GetFallbackName(Type type) => type.FullName ?? type.Name;
    }

    [DebuggerTypeProxy(typeof(DynamicComTreeDebugView))]
    [DebuggerDisplay("Expand (▶) to retrieve COM members using late invocation [late]")]
    public class DynamicComTree {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        internal readonly ComProxy Target;

        public DynamicComTree(ComProxy target) {
            Target = target;
        }
    }

    internal class DynamicComTreeDebugView {
        private readonly DynamicComTree _tree;

        public DynamicComTreeDebugView(DynamicComTree tree) {
            _tree = tree;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Properties {
            get {
                var target = _tree.Target;
                if (target == null || target.IsMissing || target.ComPointer == IntPtr.Zero)
                    return Array.Empty<object>();

                try {
                    string[] names = target.GetDebuggerMemberNames();
                    Array.Sort(names, global::System.StringComparer.OrdinalIgnoreCase);
                    var list = new global::System.Collections.Generic.List<object>(names.Length);

                    foreach (string name in names) {
                        if (name != "QueryInterface" && name != "AddRef" && name != "Release" &&
                            name != "GetTypeInfoCount" && name != "GetTypeInfo" && name != "GetIDsOfNames" && name != "Invoke") {
                            var node = new ComPropertyNode(target, name);
                            object val = node.DebuggerValue;
                            list.Add(ComCollectionItemNode.IsScalar(val)
                                ? (object)new ComScalarPropertyNode(name, val, node.TypeName)
                                : node);
                        }
                    }
                    return list.ToArray();
                }
                catch {
                    return Array.Empty<object>();
                }
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] CollectionItems => ComCollectionItemNode.CreateItems(_tree.Target as ComProxies, forceLateInvoke: true);
    }

    [DebuggerDisplay("{_value}", Name = "{_name,nq}", Type = "{_typeName,nq} [late]")]
    internal sealed class ComScalarPropertyNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _name;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly object _value;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _typeName;

        public ComScalarPropertyNode(string name, object value, string typeName) {
            _name = name;
            _value = value;
            _typeName = typeName;
        }
    }

    [DebuggerDisplay("{DebuggerValue,nq}", Name = "{Name,nq}", Type = "{TypeName,nq} [late]")]
    internal class ComPropertyNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComProxy _target;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private bool _evaluated;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private object _value;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string Name { get; }

        public ComPropertyNode(ComProxy target, string name) {
            _target = target;
            Name = name;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object Value => EvaluateCurrent();

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public object DebuggerValue {
            get {
                object value = EvaluateCurrent();
                if (_target is ComProxies && Name.Equals("Count", global::System.StringComparison.OrdinalIgnoreCase)) {
                    try {
                        int count = global::System.Convert.ToInt32(value, global::System.Globalization.CultureInfo.InvariantCulture);
                        return CollectionDebuggerDisplay.FormatCount(count);
                    }
                    catch { }
                }
                return value;
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string TypeName {
            get {
                object value = EvaluateCurrent();
                return ComGeneratedPropertyNode.GetDebuggerTypeName(value);
            }
        }

        private object EvaluateCurrent() {
            if (_evaluated)
                return _value;
            _evaluated = true;
            try {
                _value = ComInvoker.GetDynamicValue(_target, Name, _target.EffectiveInvocationMode, forceLateInvoke: true, knownDispId: -1, typeKey: string.Empty);
                if (_value is ComProxy asComProxy) {
                    asComProxy.ForceLateInvoke = true;
                    asComProxy._dbgTypeInfo = ComInvoker.InvocationContext.LastPathLabel;
                }
                return _value;
            }
            catch {
                var fallback = ComProxy.Missing();
                fallback._blockedMessage = "Unavailable in the debugger preview";
                fallback._dbgTypeInfo = ComInvoker.InvocationContext.LastPathLabel;
                return _value = fallback;
            }
        }
    }

    internal class ComProxiesUntypedDebugView {
        private readonly ComProxies _collection;
        public ComProxiesUntypedDebugView(ComProxies collection) => _collection = collection;

        public DynamicComTree _DynamicDisplay => _collection._DynamicDisplay;

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Properties => ComProxyDebugView.CreateGeneratedPropertyNodes(_collection);

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Items => ComCollectionItemNode.CreateItems(_collection, forceLateInvoke: false);
    }

    [DebuggerTypeProxy(typeof(ComProxiesUntypedDebugView))]
    [DebuggerDisplay("{DbgInfoOfValue(),nq}", Name = "{DbgInfoOfName(),nq}")]
    public class ComProxies : ComProxy, IEnumerable<ComProxy> {
        public ComProxies(object comInstance) : base(comInstance) { }
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public virtual int Count => GetValue<int>(nameof(Count), -1);

        internal bool TryGetGeneratedCount(out int count) {
            count = 0;
            if (_missing || ComPointer == IntPtr.Zero)
                return false;

            ComGeneratedMember[] members = GetDebuggerProperties();
            for (int index = 0; index < members.Length; index++) {
                ComGeneratedMember member = members[index];
                if (!member.Name.Equals(nameof(Count), global::System.StringComparison.OrdinalIgnoreCase))
                    continue;
                if (member.IsBlocked)
                    return false;

                object rawCount = ReadDebuggerProperty(member.Index);
                if (rawCount is ComProxy rawProxy)
                    rawCount = rawProxy.Value;
                if (rawCount == null)
                    return false;

                count = rawCount is int intCount
                    ? intCount
                    : global::System.Convert.ToInt32(rawCount, global::System.Globalization.CultureInfo.InvariantCulture);
                return true;
            }

            return false;
        }

        internal virtual object WrapCollectionItem(object rawItem) {
            if (rawItem == null)
                return Missing();
            if (ComStubOps.IsComObject(rawItem) || rawItem is IComWrapper) {
                var proxy = InheritTracker(ComObjectExtensions.ToComProxy(rawItem));
                if (ForceLateInvoke)
                    proxy.ForceLateInvoke = true;
                return proxy;
            }
            return rawItem;
        }

        public IEnumerator<ComProxy> GetEnumerator() {
            object rawEnum = null;
            try { rawEnum = ComInvoker.DirectInvoke(this, "_NewEnum", EffectiveInvocationMode, ForceLateInvoke, -4, ComInvokeKind.PropertyGet, TypeCacheKey, null); }
            catch (global::System.Runtime.InteropServices.COMException) when (!IsMissing) { }

            int fetchedCount = 0;
            if (rawEnum is ComPointerLease enumLease) {
                IntPtr pEnumVariant = IntPtr.Zero;
                try {
                    if (ComStubOps.QueryInterface(enumLease.ComPointer, in ComStubOps.IID_IEnumVARIANT, out pEnumVariant) < 0)
                        pEnumVariant = IntPtr.Zero;
                    while (pEnumVariant != IntPtr.Zero && ComStubOps.TryEnumVariantNext<ComProxy>(pEnumVariant, out object rawItem)) {
                        if (rawItem == null)
                            continue;
                        fetchedCount++;
                        yield return InheritTracker(ComObjectExtensions.ToComProxy(rawItem));
                    }
                }
                finally {
                    if (pEnumVariant != IntPtr.Zero)
                        ComStubOps.Release(pEnumVariant);
                    enumLease.Dispose();
                }
            }

            if (fetchedCount == 0) {
                int count = (!ForceLateInvoke && TryGetGeneratedCount(out int generatedCount)) ? generatedCount : Count;
                for (int i = 1; i <= count; i++) {
                    ComProxy item = this[i];
                    if (item != null)
                        yield return item;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    [DebuggerDisplay("{Value}", Name = "{Key,nq}", Type = "{TypeName,nq}")]
    internal readonly struct DebugEntry<T> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string Key { get; }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public T Value { get; }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _invoking;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string TypeName {
            get {
                string typeName = Value?.GetType().FullName ?? typeof(T).FullName ?? typeof(T).Name;
                return $"{typeName}{_invoking}";
            }
        }

        public DebugEntry(string key, T value, string invoking = "") {
            Key = key;
            Value = value;
            _invoking = invoking;
        }
    }

    internal sealed class ComCollectionEnumCursor {
        private readonly ComProxies _collection;
        private readonly bool _forceLateInvoke = false;
        private readonly global::System.Collections.Generic.Dictionary<int, (object Item, string Invoking)> _cachedItems =
            new global::System.Collections.Generic.Dictionary<int, (object Item, string Invoking)>();
        private ComPointerLease _enumLease = default;
        private string _invoking = ComInvoker.InvocationContext.Unknown;
        private int _nextIndex = 1;
        private bool _initialized = false;
        private bool _enumUnsupported = false;
        private bool _completed = false;

        public ComCollectionEnumCursor(ComProxies collection, bool forceLateInvoke) {
            _collection = collection;
            _forceLateInvoke = forceLateInvoke;
        }

        public void EnsureRange(int startIndex, int endIndex) {
            if (_enumUnsupported || endIndex < startIndex)
                return;

            int batchSize = _forceLateInvoke ? CollectionDebuggerDisplay.ReadBatchSizeDynamic : CollectionDebuggerDisplay.ReadBatchSize;
            if (!_initialized && startIndex > batchSize) {
                _enumUnsupported = true;
                return;
            }

            bool needsReset = false;
            for (int idx = startIndex; idx <= endIndex; idx++) {
                if (idx < _nextIndex && !_cachedItems.ContainsKey(idx)) {
                    needsReset = true;
                    break;
                }
            }

            if (needsReset)
                Reset();

            if (!_initialized) {
                _initialized = true;
                if (!TryOpenEnumerator()) {
                    _enumUnsupported = true;
                    return;
                }
            }

            while (!_completed && _nextIndex <= endIndex && _enumLease != null) {
                try {
                    if (!ComStubOps.TryEnumVariantNext<ComProxy>(_enumLease.ComPointer, out object rawItem)) {
                        _completed = true;
                        _enumLease.Dispose();
                        _enumLease = null;
                        if (_nextIndex == 1)
                            _enumUnsupported = true;
                        break;
                    }

                    int currentIndex = _nextIndex++;
                    if (currentIndex >= startIndex) {
                        if (rawItem is ComProxy rawProxy && rawProxy.ComBehavior == null)
                            _collection.InheritTracker(rawProxy);
                        object wrapped = _collection.WrapCollectionItem(rawItem);
                        if (wrapped is ComProxy proxy) {
                            if (proxy.ComBehavior == null)
                                _collection.InheritTracker(proxy);
                            if (_forceLateInvoke || _collection.ForceLateInvoke)
                                proxy.ForceLateInvoke = true;
                        }
                        string itemInvoking = ComCollectionItemNode.NormalizeInvokingLabel(_invoking, _forceLateInvoke);
                        _cachedItems[currentIndex] = (wrapped, itemInvoking);
                    }
                    else {
                        (rawItem as IDisposable)?.Dispose();
                    }
                }
                catch {
                    _completed = true;
                    _enumLease?.Dispose();
                    _enumLease = null;
                    if (_nextIndex == 1)
                        _enumUnsupported = true;
                    break;
                }
            }
        }

        public bool TryGetItem(int index, out object item, out string invoking) {
            if (_cachedItems.TryGetValue(index, out var cached)) {
                item = cached.Item;
                invoking = cached.Invoking;
                return true;
            }

            EnsureRange(index, index);
            if (_cachedItems.TryGetValue(index, out cached)) {
                item = cached.Item;
                invoking = cached.Invoking;
                return true;
            }

            item = null;
            invoking = ComInvoker.InvocationContext.Unknown;
            return false;
        }

        private void Reset() {
            _enumLease?.Dispose();
            _enumLease = null;
            _initialized = false;
            _completed = false;
            _nextIndex = 1;
        }

        private bool TryOpenEnumerator() {
            bool effectiveForceLate = _forceLateInvoke || _collection.ForceLateInvoke;
            string typeKey = _forceLateInvoke ? string.Empty : _collection.TypeCacheKey;
            object rawEnum;
            try {
                rawEnum = ComInvoker.DirectInvoke(_collection, "_NewEnum", _collection.EffectiveInvocationMode, effectiveForceLate, -4, ComInvokeKind.PropertyGet, typeKey, null);
            }
            catch {
                return false;
            }

            _invoking = ComInvoker.InvocationContext.LastPathLabel;
            var lease = rawEnum as ComPointerLease;
            if (lease == null)
                return false;

            try {
                if (ComStubOps.QueryInterface(lease.ComPointer, in ComStubOps.IID_IEnumVARIANT, out IntPtr pEnumVariant) < 0 || pEnumVariant == IntPtr.Zero)
                    return false;

                _enumLease = ComPointerLease.TakeOwnership(pEnumVariant);
                return true;
            }
            finally {
                lease.Dispose();
            }
        }
    }

    [DebuggerDisplay("{Summary,nq}", Name = "{Name,nq}", Type = "{TypeName,nq}")]
    internal sealed class ComCollectionGroupNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComProxies _collection;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly int _startIndex;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly int _endIndex;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly int _totalCount;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly bool _forceLateInvoke;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComCollectionEnumCursor _cursor;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly object[] _enumeratedItems;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private object[] _children;

        public ComCollectionGroupNode(ComProxies collection, int startIndex, int endIndex, bool forceLateInvoke, ComCollectionEnumCursor cursor, int totalCount) {
            _collection = collection;
            _startIndex = startIndex;
            _endIndex = endIndex;
            _forceLateInvoke = forceLateInvoke;
            _cursor = cursor;
            _totalCount = totalCount;
        }

        internal ComCollectionGroupNode(ComProxies collection, object[] enumeratedItems, int startIndex, int endIndex) {
            _collection = collection;
            _enumeratedItems = enumeratedItems;
            _startIndex = startIndex;
            _endIndex = endIndex;
            _totalCount = enumeratedItems.Length;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string Name => $"[{_startIndex}..{_endIndex}]";

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string Summary => $"{_endIndex - _startIndex + 1} items";

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string TypeName => _collection.GetType().FullName ?? _collection.GetType().Name;

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Items => _children ?? (_children = _enumeratedItems != null
            ? ComCollectionItemNode.CreateSlice(_collection, _enumeratedItems, _startIndex, _endIndex, _forceLateInvoke)
            : ComCollectionItemNode.CreateRange(_collection, _startIndex, _endIndex, _forceLateInvoke, _cursor, _totalCount));
    }

    [DebuggerDisplay("{_value}", Name = "{_name,nq}", Type = "{_typeName,nq}")]
    internal sealed class ComCollectionScalarNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _name;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly object _value;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _typeName;

        public ComCollectionScalarNode(int index, object value, string invoking) {
            _name = $"[{index}]";
            _value = value;
            _typeName = $"{ComGeneratedPropertyNode.GetDebuggerTypeName(value)}{invoking}";
        }
    }

    [DebuggerDisplay("{Value}", Name = "{_name,nq}", Type = "{TypeName,nq}")]
    internal sealed class ComCollectionItemNode {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComProxies _collection;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly int _index;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly int _collectionCount;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly bool _forceLateInvoke;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly ComCollectionEnumCursor _cursor;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly string _name;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private bool _evaluated;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private object _value;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private string _invoking = ComInvoker.InvocationContext.Unknown;

        public ComCollectionItemNode(ComProxies collection, int index, bool forceLateInvoke, ComCollectionEnumCursor cursor = null, int collectionCount = int.MaxValue) {
            _collection = collection;
            _index = index;
            _forceLateInvoke = forceLateInvoke;
            _cursor = cursor;
            _collectionCount = collectionCount;
            _name = $"[{index}]";
        }

        private ComCollectionItemNode(ComProxies collection, int index, bool forceLateInvoke, object rawItem, string invoking, bool alreadyWrapped = false) {
            _collection = collection;
            _index = index;
            _forceLateInvoke = forceLateInvoke;
            _collectionCount = int.MaxValue;
            _name = $"[{index}]";
            _evaluated = true;
            _invoking = NormalizeInvokingLabel(invoking, forceLateInvoke);
            BindRawItem(rawItem, alreadyWrapped);
        }

        internal static object[] CreateItems(ComProxies collection, bool forceLateInvoke) {
            if (collection == null || collection._missing || collection.ComPointer == IntPtr.Zero)
                return Array.Empty<object>();

            var cursor = new ComCollectionEnumCursor(collection, forceLateInvoke);
            try {
                int rawCount;
                if (forceLateInvoke) {
                    rawCount = global::System.Convert.ToInt32(
                        ComInvoker.GetDynamicValue(collection, "Count", collection.EffectiveInvocationMode, forceLateInvoke: true, knownDispId: -1, typeKey: string.Empty),
                        global::System.Globalization.CultureInfo.InvariantCulture);
                }
                else if (!collection.TryGetGeneratedCount(out rawCount)) {
                    rawCount = collection.Count;
                }

                if (rawCount <= 0)
                    return Array.Empty<object>();

                return CreateRange(collection, 1, rawCount, forceLateInvoke, cursor, rawCount);
            }
            catch {
                return TryCreateItemsFromEnumerator(collection, forceLateInvoke) ?? Array.Empty<object>();
            }
        }

        internal static object[] CreateRange(ComProxies collection, int startIndex, int endIndex, bool forceLateInvoke, ComCollectionEnumCursor cursor = null, int totalCount = -1) {
            int count = endIndex - startIndex + 1;
            if (count <= 0)
                return Array.Empty<object>();

            int resolvedTotal = totalCount > 0 ? totalCount : endIndex;
            bool isDebugLate = forceLateInvoke || collection.IsLate;
            int groupThreshold = isDebugLate ? CollectionDebuggerDisplay.GroupThresholdDynamic : CollectionDebuggerDisplay.GroupThreshold;
            if (count <= groupThreshold) {
                var items = new object[count];
                for (int i = 0; i < count; i++) {
                    int index = startIndex + i;
                    items[i] = new ComCollectionItemNode(collection, index, forceLateInvoke, cursor, resolvedTotal);
                }
                return items;
            }

            int step = CalculateGroupStep(count, groupThreshold);
            int groupCount = (count + step - 1) / step;
            var groups = new object[groupCount];
            for (int g = 0; g < groupCount; g++) {
                int groupStart = startIndex + (g * step);
                int groupEnd = global::System.Math.Min(endIndex, groupStart + step - 1);
                groups[g] = new ComCollectionGroupNode(collection, groupStart, groupEnd, forceLateInvoke, cursor, resolvedTotal);
            }
            return groups;
        }

        internal static object[] CreateSlice(ComProxies collection, object[] allItems, int startIndex, int endIndex, bool forceLateInvoke = false) {
            int count = endIndex - startIndex + 1;
            if (count <= 0)
                return Array.Empty<object>();

            bool isDebugLate = forceLateInvoke || collection.IsLate;
            int groupThreshold = isDebugLate ? CollectionDebuggerDisplay.GroupThresholdDynamic : CollectionDebuggerDisplay.GroupThreshold;
            if (count <= groupThreshold) {
                var items = new object[count];
                for (int i = 0; i < count; i++)
                    items[i] = allItems[startIndex - 1 + i];
                return items;
            }

            int step = CalculateGroupStep(count, groupThreshold);
            int groupCount = (count + step - 1) / step;
            var groups = new object[groupCount];
            for (int g = 0; g < groupCount; g++) {
                int groupStart = startIndex + (g * step);
                int groupEnd = global::System.Math.Min(endIndex, groupStart + step - 1);
                groups[g] = new ComCollectionGroupNode(collection, allItems, groupStart, groupEnd);
            }
            return groups;
        }

        private static int CalculateGroupStep(int count, int baseThreshold) {
            int step = baseThreshold;
            int factor = CollectionDebuggerDisplay.GroupFactor;
            while (step <= int.MaxValue / factor &&
                   (count / step > factor || (count / step == factor && count % step != 0))) {
                step *= factor;
            }
            return step;
        }

        private static object[] TryCreateItemsFromEnumerator(ComProxies collection, bool forceLateInvoke) {
            bool effectiveForceLate = forceLateInvoke || collection.ForceLateInvoke;
            string typeKey = forceLateInvoke ? string.Empty : collection.TypeCacheKey;
            object rawEnum = null;
            try {
                rawEnum = ComInvoker.DirectInvoke(collection, "_NewEnum", collection.EffectiveInvocationMode, effectiveForceLate, -4, ComInvokeKind.PropertyGet, typeKey, null);
            }
            catch {
                return null;
            }

            string invoking = ComInvoker.InvocationContext.LastPathLabel;
            var enumLease = rawEnum as ComPointerLease;
            if (enumLease == null)
                return null;

            IntPtr pEnumVariant = IntPtr.Zero;
            try {
                if (ComStubOps.QueryInterface(enumLease.ComPointer, in ComStubOps.IID_IEnumVARIANT, out pEnumVariant) < 0 || pEnumVariant == IntPtr.Zero)
                    return null;

                var items = new global::System.Collections.Generic.List<object>();
                while (ComStubOps.TryEnumVariantNext<ComProxy>(pEnumVariant, out object rawItem)) {
                    int idx = items.Count + 1;
                    object wrapped = collection.WrapCollectionItem(rawItem);
                    if (!IsExpandable(wrapped))
                        items.Add(new ComCollectionScalarNode(idx, wrapped, invoking));
                    else
                        items.Add(new ComCollectionItemNode(collection, idx, forceLateInvoke, rawItem, invoking));
                }
                if (items.Count == 0)
                    return null;

                return CreateSlice(collection, items.ToArray(), 1, items.Count, forceLateInvoke);
            }
            catch {
                return null;
            }
            finally {
                if (pEnumVariant != IntPtr.Zero)
                    ComStubOps.Release(pEnumVariant);
                enumLease.Dispose();
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object Value {
            get {
                Evaluate();
                return _value;
            }
        }

        internal static bool IsScalar(object value) => !IsExpandable(value);

        private static bool IsExpandable(object value) =>
            value != null &&
            !(value is string or bool or int or double or float or
                long or decimal or byte or sbyte or short or ushort or
                uint or ulong or char or IntPtr or UIntPtr or DateTime or Guid or Enum);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string TypeName {
            get {
                Evaluate();
                return $"{ComGeneratedPropertyNode.GetDebuggerTypeName(_value)}{DbgInfoOfType()}";
            }
        }

        private string DbgInfoOfType() => _value is ComProxy asComProxy ? asComProxy.DbgInfoOfType() : _invoking;

        internal static string NormalizeInvokingLabel(string invoking, bool forceLateInvoke) =>
            forceLateInvoke && (string.IsNullOrEmpty(invoking) || invoking == ComInvoker.InvocationContext.Unknown || invoking == ComInvoker.InvocationContext.NotEvaluated)
                ? " [late]"
                : invoking;

        private void BindRawItem(object rawItem, bool alreadyWrapped = false) {
            if (alreadyWrapped) {
                _value = rawItem;
            }
            else {
                if (rawItem is ComProxy rawProxy && rawProxy.ComBehavior == null)
                    _collection.InheritTracker(rawProxy);
                _value = _collection.WrapCollectionItem(rawItem);
            }

            if (_value is ComProxy comProxy) {
                if (comProxy.ComBehavior == null)
                    comProxy.AttachBehavior(_collection.ComBehavior);
                comProxy._dbgTypeInfo = NormalizeInvokingLabel(_invoking, _forceLateInvoke);
                if (_forceLateInvoke || _collection.ForceLateInvoke)
                    comProxy.ForceLateInvoke = true;
            }
        }

        private void Evaluate() {
            if (_evaluated)
                return;
            _evaluated = true;

            if (_cursor != null) {
                int batchSize = _forceLateInvoke ? CollectionDebuggerDisplay.ReadBatchSizeDynamic : CollectionDebuggerDisplay.ReadBatchSize;
                int batchStart = (((_index - 1) / batchSize) * batchSize) + 1;
                int batchEnd = global::System.Math.Min(_collectionCount, batchStart + batchSize - 1);
                _cursor.EnsureRange(batchStart, batchEnd);
                if (_cursor.TryGetItem(_index, out object enumeratedItem, out string enumInvoking)) {
                    _invoking = NormalizeInvokingLabel(enumInvoking, _forceLateInvoke);
                    BindRawItem(enumeratedItem, alreadyWrapped: true);
                    return;
                }
            }

            try {
                object rawItem = ComInvoker.GetIndexer(
                    _collection,
                    _index,
                    _collection.EffectiveInvocationMode,
                    forceLateInvoke: _forceLateInvoke || _collection.ForceLateInvoke,
                    typeKey: _forceLateInvoke ? string.Empty : _collection.TypeCacheKey);
                _invoking = NormalizeInvokingLabel(ComInvoker.InvocationContext.LastPathLabel, _forceLateInvoke);
                BindRawItem(rawItem);
            }
            catch {
                _invoking = NormalizeInvokingLabel(ComInvoker.InvocationContext.LastPathLabel, _forceLateInvoke);
                var fallback = ComProxy.Missing();
                fallback._blockedMessage = "Unavailable in the debugger preview";
                fallback._dbgTypeInfo = _invoking;
                _value = fallback;
            }
        }
    }

    [DebuggerDisplay("{DebuggerValue,nq}", Type = "{TypeName,nq}")]
    internal readonly struct DebugValue<T> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public T Value { get; }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string TypeName { get; }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public string DebuggerValue { get; }

        public DebugValue(T value, string typeName, string invoking, string debuggerValue = null) {
            Value = value;
            TypeName = $"{typeName}{invoking}";
            DebuggerValue = debuggerValue ?? global::System.Convert.ToString(value, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }

    internal static class CollectionDebuggerDisplay {
        internal const int GroupFactor = 10;
        internal const int GroupThreshold = 50;
        internal const int ReadBatchSize = 10;
        internal const int GroupThresholdDynamic = 10;
        internal const int ReadBatchSizeDynamic = 5;

        internal static string FormatCount(int count) =>
            count.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
    }

    internal class ComProxiesDebugView<TItem> where TItem : class {
        private readonly ComProxies _collection;
        public ComProxiesDebugView(ComProxies collection) => _collection = collection;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsMissing => _collection == null || _collection.IsMissing;
        public DynamicComTree _DynamicDisplay => _collection._DynamicDisplay;

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Properties => ComProxyDebugView.CreateGeneratedPropertyNodes(_collection);

        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public object[] Items => ComCollectionItemNode.CreateItems(_collection, forceLateInvoke: false);
    }

    public static class ComObjectExtensions {
        internal static bool IsSimpleComValue(object value) => value is
            string or bool or int or double or float or
            long or decimal or byte or sbyte or short or ushort or
            uint or ulong or char or DateTime or Guid or Enum or Array;

        public static unsafe bool TryGetComTypeIdentity(object value, out Guid typeLibGuid, out string typeName) {
            typeLibGuid = Guid.Empty;
            typeName = string.Empty;
            if (value == null)
                return false;

            if (value is IComWrapper wrapper)
                return TryGetComTypeIdentityCore(wrapper.ComPointer, releaseDispatch: false, out typeLibGuid, out typeName);

            if (value is IntPtr pointer)
                return TryGetComTypeIdentity(pointer, out typeLibGuid, out typeName);

            return false;
        }

        internal static unsafe bool TryGetComTypeIdentity(IntPtr pointer, out Guid typeLibGuid, out string typeName) {
            typeLibGuid = Guid.Empty;
            typeName = string.Empty;
            if (pointer == IntPtr.Zero)
                return false;

            if (ComStubOps.QueryInterface(pointer, in ComStubOps.IID_IDispatch, out IntPtr pDispatch) < 0)
                return false;

            return TryGetComTypeIdentityCore(pDispatch, releaseDispatch: true, out typeLibGuid, out typeName);
        }

        private static unsafe bool TryGetComTypeIdentityCore(IntPtr pDispatch, bool releaseDispatch, out Guid typeLibGuid, out string typeName) {
            typeLibGuid = Guid.Empty;
            typeName = string.Empty;
            if (pDispatch == IntPtr.Zero)
                return false;

            try {
                if (ComStubOps.TryGetVTableFunction(pDispatch, 4, out IntPtr getTypeInfoFunction)) {
                    var getTypeInfo = (delegate* unmanaged[Stdcall]<IntPtr, uint, uint, IntPtr*, int>)getTypeInfoFunction;
                    IntPtr pTypeInfo = IntPtr.Zero;

                    if (getTypeInfo(pDispatch, 0, 0, &pTypeInfo) == 0 && pTypeInfo != IntPtr.Zero) {
                        try {
                            if (ComStubOps.TryGetVTableFunction(pTypeInfo, 12, out IntPtr getDocumentationFunction)) {
                                var getDocumentation = (delegate* unmanaged[Stdcall]<IntPtr, int, IntPtr*, IntPtr*, uint*, IntPtr*, int>)getDocumentationFunction;
                                IntPtr bstrName = IntPtr.Zero;
                                if (getDocumentation(pTypeInfo, -1, &bstrName, null, null, null) == 0 && bstrName != IntPtr.Zero) {
                                    try {
                                        string docName = ComStubOps.BstrToString(bstrName) ?? string.Empty;
                                        if (!string.IsNullOrEmpty(docName)) {
                                            typeName = docName.StartsWith("_", StringComparison.Ordinal) && docName.Length > 1 ? docName.Substring(1) : docName;
                                        }
                                    }
                                    finally {
                                        ComStubOps.SysFreeString(bstrName);
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(typeName) &&
                                ComStubOps.TryGetVTableFunction(pTypeInfo, 18, out IntPtr getContainingTypeLibFunction)) {
                                var getContainingTypeLib = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr*, uint*, int>)getContainingTypeLibFunction;
                                IntPtr pTypeLib = IntPtr.Zero;
                                uint typeIndex = 0;
                                if (getContainingTypeLib(pTypeInfo, &pTypeLib, &typeIndex) == 0 && pTypeLib != IntPtr.Zero) {
                                    try {
                                        if (ComStubOps.TryGetVTableFunction(pTypeLib, 7, out IntPtr getLibAttrFunction)) {
                                            var getLibAttr = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr*, int>)getLibAttrFunction;
                                            IntPtr pLibAttr = IntPtr.Zero;
                                            if (getLibAttr(pTypeLib, &pLibAttr) == 0 && pLibAttr != IntPtr.Zero) {
                                                try {
                                                    typeLibGuid = *(Guid*)pLibAttr;
                                                }
                                                finally {
                                                    if (ComStubOps.TryGetVTableFunction(pTypeLib, 12, out IntPtr releaseLibAttrFunction)) {
                                                        var releaseLibAttr = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr, void>)releaseLibAttrFunction;
                                                        releaseLibAttr(pTypeLib, pLibAttr);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    finally {
                                        ComStubOps.Release(pTypeLib);
                                    }
                                }
                            }
                        }
                        finally {
                            ComStubOps.Release(pTypeInfo);
                        }
                    }
                }
            }
            catch { }
            finally {
                if (releaseDispatch)
                    ComStubOps.Release(pDispatch);
            }

            return !string.IsNullOrEmpty(typeName);
        }

        public static string GetComTypeName(object value) =>
            TryGetComTypeIdentity(value, out _, out string typeName) ? typeName : string.Empty;

        public static ComProxy ToComProxy(this object ComStub) {
            if (ComStub == null)
                return ComProxy.Missing();
            bool isPoly = (ComStub as ComProxy)?.IsPoly ?? false;
            bool forceLateInvoke = (ComStub as ComProxy)?.ForceLateInvoke ?? false;
            if (ComStub is ComProxy asComProxy) {
                if (asComProxy.GetType() == typeof(ComProxy) && !asComProxy.IsMissing && asComProxy.ComPointer != IntPtr.Zero) {
                    var resolvedFromPointer = ComProxyFactory.Resolve(asComProxy.ComPointer);
                    if (resolvedFromPointer.GetType() != typeof(ComProxy)) {
                        if (asComProxy.ComBehavior != null && resolvedFromPointer.ComBehavior == null)
                            resolvedFromPointer.AttachBehavior(asComProxy.ComBehavior);
                        if (isPoly)
                            resolvedFromPointer.IsPoly = true;
                        if (forceLateInvoke)
                            resolvedFromPointer.ForceLateInvoke = true;
                        asComProxy.Dispose();
                        return resolvedFromPointer;
                    }
                    resolvedFromPointer.Dispose();
                }
                return asComProxy;
            }
            if (ComStub is ComPointerLease lease) {
                try {
                    var resolvedLease = ComProxyFactory.Resolve(lease);
                    if (isPoly)
                        resolvedLease.IsPoly = true;
                    if (forceLateInvoke)
                        resolvedLease.ForceLateInvoke = true;
                    return resolvedLease;
                }
                finally { lease.Dispose(); }
            }
            var resolved = ComProxyFactory.Resolve(ComStub);
            if (isPoly)
                resolved.IsPoly = true;
            if (forceLateInvoke)
                resolved.ForceLateInvoke = true;
            return resolved;
        }

        public static ComProxies AsCollection(this ComProxy comProxy) {
            if (comProxy == null || comProxy.ComPointer == IntPtr.Zero)
                throw new ArgumentNullException(nameof(comProxy));
            var collection = new ComProxies(comProxy);
            if (comProxy.IsPoly)
                collection.IsPoly = true;
            if (comProxy.ForceLateInvoke)
                collection.ForceLateInvoke = true;
            return collection;
        }

        public static ComProxies<TItem> AsCollection<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TItem>(this ComProxy comProxy) where TItem : class {
            if (comProxy == null || comProxy.ComPointer == IntPtr.Zero)
                throw new ArgumentNullException(nameof(comProxy));
            var collection = new ComProxies<TItem>(comProxy);
            if (comProxy.IsPoly)
                collection.IsPoly = true;
            if (comProxy.ForceLateInvoke)
                collection.ForceLateInvoke = true;
            return collection;
        }

        public static TExt AsExternal<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TExt>(this object value) where TExt : class {
            if (value == null)
                throw new ArgumentNullException(nameof(value));
            bool isPoly = (value as IComBindingState)?.IsPoly ?? false;
            bool forceLateInvoke = (value as IComBindingState)?.ForceLateInvoke ?? false;
            if (value is TExt ext) {
                if (ext is IComBindingState externalState) {
                    if (isPoly)
                        externalState.IsPoly = true;
                    if (forceLateInvoke)
                        externalState.ForceLateInvoke = true;
                }
                return ext;
            }
            if (!ComStubOps.IsComObject(value))
                throw new InvalidOperationException("The object is not a valid COM pointer.");
            object target = value;
            try {
                var inst = (TExt)global::System.Activator.CreateInstance(typeof(TExt), target);
                if (inst is IComBindingState instanceState) {
                    if (isPoly)
                        instanceState.IsPoly = true;
                    if (forceLateInvoke)
                        instanceState.ForceLateInvoke = true;
                }
                return inst;
            }
            catch (global::System.Exception ex) { throw new global::System.InvalidCastException($"Failed to initialize external type {typeof(TExt).Name}.", ex); }
        }

        public static ComProxy[] NormalizeSelection(object rawSelection) {
            if (rawSelection == null || rawSelection is global::System.Reflection.Missing)
                return Array.Empty<ComProxy>();
            if (rawSelection is ComProxy[] existingArr)
                return existingArr;
            var single = rawSelection.ToComProxy();
            return new ComProxy[] { single };
        }

        public static object As([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type wrapperType, object comStub) {
            if (comStub == null)
                throw new ArgumentNullException(nameof(comStub));

            ComProxy asComProxy = comStub as ComProxy;
            IComBindingState wrapperState = comStub as IComBindingState;

            bool asComProxyIsPoly = wrapperState?.IsPoly ?? false;
            bool forceLateInvoke = wrapperState?.ForceLateInvoke ?? false;

            if (wrapperType.IsInstanceOfType(comStub)) {
                return comStub;
            }

            if (wrapperType == typeof(string)) {
                if (asComProxy != null) {
                    if (asComProxy.IsMissing)
                        return null;
                    if (asComProxy.Value != null)
                        return asComProxy.Value.ToString() ?? string.Empty;
                    return asComProxy.ToString();
                }
                return comStub.ToString();
            }

            if (wrapperType == typeof(string[]) && asComProxy != null) {
                return (string[])asComProxy;
            }

            if (wrapperType == typeof(double[]) && asComProxy != null) {
                return (double[])asComProxy;
            }

            if (comStub is ComPointerLease lease) {
                try {
                    object result = wrapperType == typeof(ComProxy)
                        ? new ComProxy(lease)
                        : Activator.CreateInstance(wrapperType, new object[] { lease });
                    if (result is IComBindingState resultState) {
                        if (asComProxyIsPoly)
                            resultState.IsPoly = true;
                        if (forceLateInvoke)
                            resultState.ForceLateInvoke = true;
                    }
                    return result;
                }
                catch (global::System.Exception ex) {
                    throw new global::System.InvalidCastException($"Failed to create a wrapper of type {wrapperType.Name} from a COM pointer.", ex);
                }
                finally {
                    lease.Dispose();
                }
            }

            if (asComProxy == null) {
                if (comStub is IntPtr ptr) {
                    asComProxy = new ComProxy(ptr);
                }
                else if (comStub is DBNull || comStub is global::System.Reflection.Missing) {
                    asComProxy = ComProxy.Missing();
                }
                else if (comStub is IComWrapper wrapper) {
                    asComProxy = new ComProxy(wrapper);
                }
                else if (IsSimpleComValue(comStub)) {
                    asComProxy = new ComProxy(comStub);
                }
                else {
                    throw new InvalidCastException($"The input object is neither a ComProxy nor an IComWrapper (type: {comStub.GetType().FullName}).");
                }
            }

            if (wrapperType == typeof(ComProxy)) {
                return asComProxy;
            }

            try {
                object result = Activator.CreateInstance(wrapperType, new object[] { asComProxy });
                if (result is IComBindingState resultState) {
                    if (asComProxyIsPoly)
                        resultState.IsPoly = true;
                    if (forceLateInvoke)
                        resultState.ForceLateInvoke = true;
                }
                if (result is ComProxy localResult) {
                    localResult._missing = asComProxy._missing;
                    localResult._nullVariant = asComProxy._nullVariant;
                }
                return result;
            }
            catch (global::System.Exception ex) {
                throw new global::System.InvalidCastException($"Failed to create a wrapper of type {wrapperType.Name} from a ComProxy object.", ex);
            }
        }

        public static TWrapper As<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWrapper>(this object ComStub) where TWrapper : class {
            return (TWrapper)As(typeof(TWrapper), ComStub);
        }

        public static ComProxy Resolve(this ComProxy proxy) {
            if (proxy == null || proxy.IsMissing || proxy.ComPointer == IntPtr.Zero)
                return proxy ?? ComProxy.Missing();

            ComProxy resolved = ComProxyFactory.Resolve(proxy.ComPointer);
            if (resolved.GetType() == typeof(ComProxy) || resolved.GetType() == proxy.GetType()) {
                if (!ReferenceEquals(resolved, proxy))
                    resolved.Dispose();
                return proxy;
            }

            if (proxy.ComBehavior != null && resolved.ComBehavior == null)
                resolved.AttachBehavior(proxy.ComBehavior);
            resolved.IsPoly = proxy.IsPoly;
            resolved.ForceLateInvoke = proxy.ForceLateInvoke;
            resolved._dbgTypeInfo = proxy._dbgTypeInfo;
            return resolved;
        }
    }

    // =========================================================================
    // STATIC TYPE FACTORY (REFLECTION-FREE PATTERN MATCHING FOR NATIVE AOT)
    // =========================================================================
    public static partial class ComProxyFactory {
        private sealed class ScopedTypeKeyComparer : IEqualityComparer<(Guid TypeLibGuid, string TypeName)> {
            public bool Equals((Guid TypeLibGuid, string TypeName) x, (Guid TypeLibGuid, string TypeName) y) =>
                x.TypeLibGuid == y.TypeLibGuid &&
                string.Equals(x.TypeName, y.TypeName, StringComparison.OrdinalIgnoreCase);

            public int GetHashCode((Guid TypeLibGuid, string TypeName) obj) {
                unchecked {
                    int hash = obj.TypeLibGuid.GetHashCode();
                    hash = (hash * 397) ^ (obj.TypeName != null ? StringComparer.OrdinalIgnoreCase.GetHashCode(obj.TypeName) : 0);
                    return hash;
                }
            }
        }

        private static readonly Dictionary<(Guid TypeLibGuid, string TypeName), Func<object, ComProxy>> _scopedTypeRegistry =
            new Dictionary<(Guid TypeLibGuid, string TypeName), Func<object, ComProxy>>(new ScopedTypeKeyComparer());
        private static readonly Dictionary<string, Func<object, ComProxy>> _typeRegistry =
            new Dictionary<string, Func<object, ComProxy>>(StringComparer.OrdinalIgnoreCase);

        private static bool TryCreateWrapper(Guid typeLibGuid, string comTypeName, object target, out ComProxy resolved) {
            resolved = null;
            if (string.IsNullOrEmpty(comTypeName))
                return false;

            string baseTypeName = comTypeName.Length > 2 && comTypeName[0] == 'I' && char.IsUpper(comTypeName[1]) && char.IsLetter(comTypeName[1])
                ? comTypeName.Substring(1)
                : null;

            if (typeLibGuid != Guid.Empty) {
                if (_scopedTypeRegistry.TryGetValue((typeLibGuid, comTypeName), out var scopedCreator)) {
                    resolved = scopedCreator(target);
                    return true;
                }
                if (baseTypeName != null && _scopedTypeRegistry.TryGetValue((typeLibGuid, baseTypeName), out scopedCreator)) {
                    resolved = scopedCreator(target);
                    return true;
                }
            }

            if (_typeRegistry.TryGetValue(comTypeName, out var creator)) {
                resolved = creator(target);
                return true;
            }
            if (baseTypeName != null && _typeRegistry.TryGetValue(baseTypeName, out creator)) {
                resolved = creator(target);
                return true;
            }

            return false;
        }

        public static ComProxy Resolve(IntPtr comPointer) {
            if (comPointer == IntPtr.Zero)
                return ComProxy.Missing();

            if (ComObjectExtensions.TryGetComTypeIdentity(comPointer, out Guid typeLibGuid, out string comTypeName) &&
                TryCreateWrapper(typeLibGuid, comTypeName, comPointer, out ComProxy resolved)) {
                return resolved;
            }

            return new ComProxy(comPointer);
        }

        public static ComProxy Resolve(object rawCom) {
            if (rawCom == null)
                return ComProxy.Missing();
            if (rawCom is ComProxy proxy)
                return proxy;
            if (rawCom is IntPtr ptr)
                return Resolve(ptr);
            object target = rawCom;
            if (!ComStubOps.IsComObject(target))
                return new ComProxy(target);

            if (ComObjectExtensions.TryGetComTypeIdentity(target, out Guid typeLibGuid, out string comTypeName) &&
                TryCreateWrapper(typeLibGuid, comTypeName, target, out ComProxy resolved)) {
                return resolved;
            }

            return new ComProxy(target);
        }
    }
#if UIA_ADAPTER_TEMPLATE
}
#endif
