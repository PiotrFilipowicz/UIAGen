//------------------------------------------------------------------------------
// <copyright file="VariantCodec.cs" company="Piotr Filipowicz">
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

namespace UiaAdapter.ComRuntime {
    public static unsafe class VariantCodec {
        public static void Encode(object value, void* destination) => ComStubOps.ObjectToVariant(value, destination);

        public static object Decode<TEmpty>(void* source) where TEmpty : class, IComVariantValue, new() =>
            ComStubOps.VariantToObject<TEmpty>(source);

        public static void InitializeByRef(ushort wireType, bool isInput, object inputValue,
            byte* buffer, int variantSize) =>
            ComStubOps.InitByRefBuffer(wireType, isInput, inputValue, buffer, variantSize);

        public static object ReadByRef<TEmpty>(ushort wireType, byte* buffer, byte* temporaryVariant)
            where TEmpty : class, IComVariantValue, new() =>
            ComStubOps.ReadByRefBuffer<TEmpty>(wireType, buffer, temporaryVariant)!;

        public static void ClearByRef(ushort wireType, byte* buffer) =>
            ComStubOps.ClearByRefBuffer(wireType, buffer);
    }
}
