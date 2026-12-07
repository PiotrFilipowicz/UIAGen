//------------------------------------------------------------------------------
// <copyright file="ComUnions.cs" company="Piotr Filipowicz">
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

public interface IUnionConvertible : global::System.IConvertible {
    object Value { get; }
}

internal static class UnionConvertible {
    internal static global::System.TypeCode GetTypeCode(object value) =>
        global::System.Convert.GetTypeCode(value);
    internal static bool ToBoolean(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToBoolean(value, provider);
    internal static byte ToByte(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToByte(value, provider);
    internal static char ToChar(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToChar(value, provider);
    internal static global::System.DateTime ToDateTime(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToDateTime(value, provider);
    internal static decimal ToDecimal(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToDecimal(value, provider);
    internal static double ToDouble(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToDouble(value, provider);
    internal static short ToInt16(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToInt16(value, provider);
    internal static int ToInt32(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToInt32(value, provider);
    internal static long ToInt64(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToInt64(value, provider);
    internal static sbyte ToSByte(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToSByte(value, provider);
    internal static float ToSingle(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToSingle(value, provider);
    internal static string ToString(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToString(value, provider) ?? string.Empty;
    internal static object ToType(object value, global::System.Type conversionType, global::System.IFormatProvider provider) =>
        value is global::System.IConvertible conv
            ? conv.ToType(conversionType, provider)
            : global::System.Convert.ChangeType(value, conversionType, provider);
    internal static ushort ToUInt16(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToUInt16(value, provider);
    internal static uint ToUInt32(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToUInt32(value, provider);
    internal static ulong ToUInt64(object value, global::System.IFormatProvider provider) =>
        global::System.Convert.ToUInt64(value, provider);

    // Opcjonalnie dla jawnego rzutowania (decimal)union, gdy Excel zwróci double:
    internal static T Cast<T>(object value) {
        if (value is T typed)
            return typed;
        if (value != null && typeof(T).IsValueType &&
            (value is sbyte || value is byte || value is short || value is ushort ||
             value is int || value is uint || value is long || value is ulong ||
             value is float || value is double || value is decimal)) {
            if (typeof(T).IsEnum)
                return (T)global::System.Enum.ToObject(typeof(T), global::System.Convert.ChangeType(value, global::System.Enum.GetUnderlyingType(typeof(T)), global::System.Globalization.CultureInfo.InvariantCulture));
            if (typeof(T) == typeof(sbyte) || typeof(T) == typeof(byte) ||
                typeof(T) == typeof(short) || typeof(T) == typeof(ushort) || typeof(T) == typeof(int) ||
                typeof(T) == typeof(uint) || typeof(T) == typeof(long) || typeof(T) == typeof(ulong) ||
                typeof(T) == typeof(float) || typeof(T) == typeof(double) || typeof(T) == typeof(decimal)) {
                return (T)global::System.Convert.ChangeType(value, typeof(T), global::System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        return (T)value;
    }
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2>(T1 value) => new ComUnion<T1, T2>(value);
    public static implicit operator ComUnion<T1, T2>(T2 value) => new ComUnion<T1, T2>(value);
    public static explicit operator T1(ComUnion<T1, T2> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2> union) => (T2)union.Value;
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3>(T1 value) => new ComUnion<T1, T2, T3>(value);
    public static implicit operator ComUnion<T1, T2, T3>(T2 value) => new ComUnion<T1, T2, T3>(value);
    public static implicit operator ComUnion<T1, T2, T3>(T3 value) => new ComUnion<T1, T2, T3>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3> union) => UnionConvertible.Cast<T3>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3, T4> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public ComUnion(T4 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3, T4>(T1 value) => new ComUnion<T1, T2, T3, T4>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4>(T2 value) => new ComUnion<T1, T2, T3, T4>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4>(T3 value) => new ComUnion<T1, T2, T3, T4>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4>(T4 value) => new ComUnion<T1, T2, T3, T4>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3, T4> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3, T4> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3, T4> union) => UnionConvertible.Cast<T3>(union.Value);
    public static explicit operator T4(ComUnion<T1, T2, T3, T4> union) => UnionConvertible.Cast<T4>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3, T4, T5> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public ComUnion(T4 value) => Value = value;
    public ComUnion(T5 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3, T4, T5>(T1 value) => new ComUnion<T1, T2, T3, T4, T5>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5>(T2 value) => new ComUnion<T1, T2, T3, T4, T5>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5>(T3 value) => new ComUnion<T1, T2, T3, T4, T5>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5>(T4 value) => new ComUnion<T1, T2, T3, T4, T5>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5>(T5 value) => new ComUnion<T1, T2, T3, T4, T5>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3, T4, T5> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3, T4, T5> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3, T4, T5> union) => UnionConvertible.Cast<T3>(union.Value);
    public static explicit operator T4(ComUnion<T1, T2, T3, T4, T5> union) => UnionConvertible.Cast<T4>(union.Value);
    public static explicit operator T5(ComUnion<T1, T2, T3, T4, T5> union) => UnionConvertible.Cast<T5>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3, T4, T5, T6> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public ComUnion(T4 value) => Value = value;
    public ComUnion(T5 value) => Value = value;
    public ComUnion(T6 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6>(T1 value) => new ComUnion<T1, T2, T3, T4, T5, T6>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6>(T2 value) => new ComUnion<T1, T2, T3, T4, T5, T6>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6>(T3 value) => new ComUnion<T1, T2, T3, T4, T5, T6>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6>(T4 value) => new ComUnion<T1, T2, T3, T4, T5, T6>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6>(T5 value) => new ComUnion<T1, T2, T3, T4, T5, T6>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6>(T6 value) => new ComUnion<T1, T2, T3, T4, T5, T6>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3, T4, T5, T6> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3, T4, T5, T6> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3, T4, T5, T6> union) => UnionConvertible.Cast<T3>(union.Value);
    public static explicit operator T4(ComUnion<T1, T2, T3, T4, T5, T6> union) => UnionConvertible.Cast<T4>(union.Value);
    public static explicit operator T5(ComUnion<T1, T2, T3, T4, T5, T6> union) => UnionConvertible.Cast<T5>(union.Value);
    public static explicit operator T6(ComUnion<T1, T2, T3, T4, T5, T6> union) => UnionConvertible.Cast<T6>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3, T4, T5, T6, T7> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public ComUnion(T4 value) => Value = value;
    public ComUnion(T5 value) => Value = value;
    public ComUnion(T6 value) => Value = value;
    public ComUnion(T7 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T1 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T2 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T3 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T4 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T5 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T6 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7>(T7 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T3>(union.Value);
    public static explicit operator T4(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T4>(union.Value);
    public static explicit operator T5(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T5>(union.Value);
    public static explicit operator T6(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T6>(union.Value);
    public static explicit operator T7(ComUnion<T1, T2, T3, T4, T5, T6, T7> union) => UnionConvertible.Cast<T7>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public ComUnion(T4 value) => Value = value;
    public ComUnion(T5 value) => Value = value;
    public ComUnion(T6 value) => Value = value;
    public ComUnion(T7 value) => Value = value;
    public ComUnion(T8 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T1 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T2 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T3 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T4 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T5 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T6 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T7 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(T8 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T3>(union.Value);
    public static explicit operator T4(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T4>(union.Value);
    public static explicit operator T5(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T5>(union.Value);
    public static explicit operator T6(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T6>(union.Value);
    public static explicit operator T7(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T7>(union.Value);
    public static explicit operator T8(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8> union) => UnionConvertible.Cast<T8>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

[global::System.Runtime.CompilerServices.Union]
public readonly struct ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> : global::System.Runtime.CompilerServices.IUnion, IUnionConvertible {
    public object Value { get; }
    public ComUnion(T1 value) => Value = value;
    public ComUnion(T2 value) => Value = value;
    public ComUnion(T3 value) => Value = value;
    public ComUnion(T4 value) => Value = value;
    public ComUnion(T5 value) => Value = value;
    public ComUnion(T6 value) => Value = value;
    public ComUnion(T7 value) => Value = value;
    public ComUnion(T8 value) => Value = value;
    public ComUnion(T9 value) => Value = value;
    public T As<T>() where T : class => Value as T;
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T1 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T2 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T3 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T4 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T5 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T6 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T7 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T8 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static implicit operator ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T9 value) => new ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9>(value);
    public static explicit operator T1(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T1>(union.Value);
    public static explicit operator T2(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T2>(union.Value);
    public static explicit operator T3(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T3>(union.Value);
    public static explicit operator T4(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T4>(union.Value);
    public static explicit operator T5(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T5>(union.Value);
    public static explicit operator T6(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T6>(union.Value);
    public static explicit operator T7(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T7>(union.Value);
    public static explicit operator T8(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T8>(union.Value);
    public static explicit operator T9(ComUnion<T1, T2, T3, T4, T5, T6, T7, T8, T9> union) => UnionConvertible.Cast<T9>(union.Value);
    global::System.TypeCode global::System.IConvertible.GetTypeCode() => UnionConvertible.GetTypeCode(Value);
    bool global::System.IConvertible.ToBoolean(global::System.IFormatProvider provider) => UnionConvertible.ToBoolean(Value, provider);
    byte global::System.IConvertible.ToByte(global::System.IFormatProvider provider) => UnionConvertible.ToByte(Value, provider);
    char global::System.IConvertible.ToChar(global::System.IFormatProvider provider) => UnionConvertible.ToChar(Value, provider);
    global::System.DateTime global::System.IConvertible.ToDateTime(global::System.IFormatProvider provider) => UnionConvertible.ToDateTime(Value, provider);
    decimal global::System.IConvertible.ToDecimal(global::System.IFormatProvider provider) => UnionConvertible.ToDecimal(Value, provider);
    double global::System.IConvertible.ToDouble(global::System.IFormatProvider provider) => UnionConvertible.ToDouble(Value, provider);
    short global::System.IConvertible.ToInt16(global::System.IFormatProvider provider) => UnionConvertible.ToInt16(Value, provider);
    int global::System.IConvertible.ToInt32(global::System.IFormatProvider provider) => UnionConvertible.ToInt32(Value, provider);
    long global::System.IConvertible.ToInt64(global::System.IFormatProvider provider) => UnionConvertible.ToInt64(Value, provider);
    sbyte global::System.IConvertible.ToSByte(global::System.IFormatProvider provider) => UnionConvertible.ToSByte(Value, provider);
    float global::System.IConvertible.ToSingle(global::System.IFormatProvider provider) => UnionConvertible.ToSingle(Value, provider);
    string global::System.IConvertible.ToString(global::System.IFormatProvider provider) => UnionConvertible.ToString(Value, provider);
    object global::System.IConvertible.ToType(global::System.Type conversionType, global::System.IFormatProvider provider) => UnionConvertible.ToType(Value, conversionType, provider);
    ushort global::System.IConvertible.ToUInt16(global::System.IFormatProvider provider) => UnionConvertible.ToUInt16(Value, provider);
    uint global::System.IConvertible.ToUInt32(global::System.IFormatProvider provider) => UnionConvertible.ToUInt32(Value, provider);
    ulong global::System.IConvertible.ToUInt64(global::System.IFormatProvider provider) => UnionConvertible.ToUInt64(Value, provider);
}

#if UIA_ADAPTER_TEMPLATE
}
#endif
