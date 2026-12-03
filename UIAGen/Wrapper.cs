//------------------------------------------------------------------------------
// <copyright file="Wrapper.cs" company="Piotr Filipowicz">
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
using System.Runtime.Versioning;
using System.Text;

[assembly: SupportedOSPlatform("windows")]

namespace UiaAdapter;

[SupportedOSPlatform("windows")]
public partial class UiaAdapterWrapper {
    // --- COLLECTION MAPPING OVERRIDES BY APPLICATION ---
    private static readonly Dictionary<string, Dictionary<string, string[]>> AppSpecificCollectionMappings = new(StringComparer.OrdinalIgnoreCase) {
        ["MSWord"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Characters",                        ["Range"] },
            { "Words",                             ["Range"] },
            { "Sentences",                         ["Range"] },
            { "Runs",                              ["Range"] },
            { "StoryRanges",                       ["Range"] },
            { "ProofreadingErrors",                ["Range"] },
            { "SpellingErrors",                    ["Range"] },
            { "GrammaticalErrors",                 ["Range"] },
            { "FontNames",                         ["string"] },
            { "PortraitFontNames",                 ["string"] },
            { "LandscapeFontNames",                ["string"] },
            { "TablesOfAuthoritiesCategories",     ["TableOfAuthoritiesCategory"] },
            { "HeadersFooters",                    ["HeaderFooter"] },
            { "ListParagraphs",                    ["Paragraph"] },
            { "HangulHanjaConversionDictionaries", ["Dictionary"] },
            { "KeysBoundTo",                       ["KeyBinding"] },
            { "RepeatingSectionItemColl",          ["RepeatingSectionItem"] }
        },
        ["MSExcel"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Sheets",               ["Worksheet"] },
            { "Range",                ["Range"] },
            { "Cells",                ["Range"] },
            { "Rows",                 ["Range"] },
            { "Columns",              ["Range"] },
            { "Areas",                ["Range"] },
            { "FullSeriesCollection", ["Series"] },
            { "CategoryCollection",   ["ChartCategory"] },
            { "CalculatedFields",     ["PivotField"] },
            { "CalculatedItems",      ["PivotItem"] }
        },
        ["MSPowerPoint"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Characters",           ["TextRange"] },
            { "Words",                ["TextRange"] },
            { "Sentences",            ["TextRange"] },
            { "SlideRange",           ["Slide"] },
            { "ShapeRange",           ["Shape"] },
            { "Placeholders",         ["Shape"] },
            { "Tags",                 ["string"] },
            { "FullSeriesCollection", ["Series"] },
            { "CategoryCollection",   ["ChartCategory"] }
        },
        ["MSAccess"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "AllForms",             ["AccessObject"] },
            { "AllReports",           ["AccessObject"] },
            { "AllTables",            ["AccessObject"] },
            { "AllQueries",           ["AccessObject"] },
            { "AllDataAccessPages",   ["AccessObject"] },
            { "AllMacros",            ["AccessObject"] },
            { "AllModules",           ["AccessObject"] },
            { "AllViews",             ["AccessObject"] },
            { "AllFunctions",         ["AccessObject"] },
            { "AllStoredProcedures",  ["AccessObject"] },
            { "AllDatabaseDiagrams",  ["AccessObject"] }
        },
        ["Office"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "FileDialogSelectedItems", ["string"] },
            { "SignatureSet",            ["Signature"] }
        },
        ["AutoCAD"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "AcadMenuBar",      ["AcadPopupMenu"] },
            { "AcadPopupMenu",    ["AcadPopupMenuItem"] },
            { "AcadToolbar",      ["AcadToolbarItem"] },
            { "AcadSelectionSet", ["AcadEntity"] }
        },
        ["AXDBLib"] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "AcadBlock",          ["AcadEntity"] },
            { "AcadModelSpace",     ["AcadEntity"] },
            { "AcadPaperSpace",     ["AcadEntity"] },
            { "AcadGroup",          ["AcadEntity"] },
            { "AcadDictionary",     ["AcadObject"] },
            { "AcadSectionManager", ["AcadSection"] }
        },
    };

// --- PROPERTIES EXCLUDED FROM DEBUGGER EVALUATION ---
private static readonly Dictionary<string, HashSet<string>> AppDebuggerBlacklist = new(StringComparer.OrdinalIgnoreCase) {
    ["MSWord"] = new(StringComparer.OrdinalIgnoreCase)
    {
            "MailEnvelope",
            "Document.MailEnvelope",
            "MailMerge",
            "Document.MailMerge",
            "RoutingSlip",
            "Document.RoutingSlip",
            "Mailer",
            "Document.Mailer"
        },
    ["MSExcel"] = new(StringComparer.OrdinalIgnoreCase)
    {
            "MailEnvelope",
            "Mailer"
        }
};

private static readonly HashSet<string> AdobeObjectsSignatureMethods = new(StringComparer.OrdinalIgnoreCase) {
        "Count",
        "Add",
        "Remove",
        "ItemByID",
        "ItemByRange",
        "AnyItem",

        "FirstItem",
        "LastItem",
        "MiddleItem",
        "PreviousItem",
        "NextItem",
    };

internal bool HasAdobeObjectsModel { get; private set; }

private bool MatchesAppKey(string appKey) {
    if (AdapterClassName.Contains(appKey, StringComparison.OrdinalIgnoreCase))
        return true;

    string stripped = appKey.StartsWith("MS", StringComparison.OrdinalIgnoreCase)
        ? appKey[2..]
        : appKey;

    foreach (string segment in AdapterClassName.Split('.')) {
        if (segment.Equals(appKey, StringComparison.OrdinalIgnoreCase) ||
            segment.Equals(stripped, StringComparison.OrdinalIgnoreCase)) {
            return true;
        }
    }

    return false;
}

private static readonly HashSet<string> CSharpKeywords = new(StringComparer.Ordinal)
{
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed",
        "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw",
        "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using",
        "virtual", "void", "volatile", "while"
    };

private readonly Dictionary<Guid, string> ExternalTypeLibs = new();

internal readonly HashSet<string> KnownEnums = new(StringComparer.OrdinalIgnoreCase);
internal readonly HashSet<string> KnownExternalEnums = new(StringComparer.OrdinalIgnoreCase);
internal readonly HashSet<string> KnownInterfaces = new(StringComparer.OrdinalIgnoreCase);
internal readonly HashSet<string> DiscoveredObjectsMembers = new(StringComparer.OrdinalIgnoreCase);
internal readonly string AdapterClassName;
internal readonly string RootNamespace;
internal readonly Guid TypeLibGuid;
private readonly bool _emitInfrastructure;
private readonly ITypeLib typeLib;
private readonly TypeNameResolver _typeNameResolver;

internal StringBuilder InfrastructureBuilder { get; private set; } = new();
internal StringBuilder EnumsBuilder { get; private set; } = new();
internal StringBuilder WrappersBuilder { get; private set; } = new();

internal UiaAdapterWrapper(
    string AdapterClassName,
    ITypeLib typeLib,
    Dictionary<string, ITypeLib>? externalLibs = null,
    string? rootNamespace = null,
    bool emitInfrastructure = true) {

    this.AdapterClassName = AdapterClassName;
    this.RootNamespace = string.IsNullOrWhiteSpace(rootNamespace) ? AdapterClassName : rootNamespace;
    this._emitInfrastructure = emitInfrastructure;
    this.typeLib = typeLib;
    this.TypeLibGuid = TypeInfoDescriptor.LibraryAttributes(typeLib).guid;
    this._typeNameResolver = new TypeNameResolver(AdapterClassName, KnownInterfaces, KnownEnums,
        KnownExternalInterfaces, KnownExternalEnums);

    if (externalLibs != null) {
        foreach (var kvp in externalLibs) {
            if (kvp.Value != null) {
                TYPELIBATTR attr = TypeInfoDescriptor.LibraryAttributes(kvp.Value);
                ExternalTypeLibs[attr.guid] = kvp.Key;
                PreScanTypeLibrary(kvp.Value, kvp.Key);
            }
        }
    }
    PreScanTypeLibrary(typeLib);
    GenerateBuilders();
}

private bool IsDebuggerBlacklisted(string className, string memberName) {
    string fullPath = $"{AdapterClassName}.{className}.{memberName}";
    string classMember = $"{className}.{memberName}";

    foreach (var appKey in AppDebuggerBlacklist.Keys) {
        if (MatchesAppKey(appKey)) {
            var set = AppDebuggerBlacklist[appKey];
            if (set.Contains(memberName) || set.Contains(classMember) || set.Contains(fullPath)) {
                return true;
            }
        }
    }
    return false;
}

internal static string GetBaseName(string name) {
    if (string.IsNullOrEmpty(name))
        return "Object";
    string clean = name.StartsWith("_") && name.Length > 1 ? name[1..] : name;
    if (clean.Length > 2 && clean[0] == 'I' && char.IsUpper(clean[1]) && char.IsLetter(clean[1])) {
        return clean[1..];
    }
    return clean;
}

internal static string CleanName(string name) => GetBaseName(name);

private static bool IsPrimitiveType(string typeName) {
    return typeName switch {
        "bool" or "byte" or "sbyte" or "short" or "ushort" or "int" or "uint" or "long" or "ulong" or "float" or "double" or "decimal" => true,
        _ => false
    };
}

private static string Sanitize(string name) => Sanitize(name, "_param");

private static string Sanitize(string name, string fallback) {
    if (string.IsNullOrWhiteSpace(name))
        return fallback;

    var sb = new StringBuilder(name.Length);
    bool hasLetterOrDigit = false;
    foreach (char c in name) {
        if (char.IsLetterOrDigit(c)) {
            sb.Append(c);
            hasLetterOrDigit = true;
        }
        else if (c == '_') {
            sb.Append(c);
        }
        else if (!char.IsControl(c)) {
            sb.Append('_');
        }
    }

    if (!hasLetterOrDigit || sb.Length == 0)
        return fallback;

    string cleaned = sb.ToString();
    if (char.IsDigit(cleaned[0]))
        cleaned = "_" + cleaned;

    return CSharpKeywords.Contains(cleaned) ? "@" + cleaned : cleaned;
}

private static string SafeMemberName(string memberName, string className) {
    string sanitized = Sanitize(memberName);
    if (string.Equals(sanitized.TrimStart('@'), className.TrimStart('@'), StringComparison.OrdinalIgnoreCase) ||
        sanitized.Equals("Missing", StringComparison.OrdinalIgnoreCase) ||
        sanitized.Equals("GetMissing", StringComparison.OrdinalIgnoreCase)) {
        return sanitized + "Value";
    }
    return sanitized;
}

private static long ReadEnumConstant(nint variant) {
    ushort vt = unchecked((ushort)Marshal.ReadInt16(variant));
    return vt switch {
        2 => Marshal.ReadInt16(variant, 8),                         // VT_I2
        3 or 22 => Marshal.ReadInt32(variant, 8),                   // VT_I4 / VT_INT
        16 => unchecked((sbyte)Marshal.ReadByte(variant, 8)),       // VT_I1
        17 => Marshal.ReadByte(variant, 8),                         // VT_UI1
        18 => unchecked((ushort)Marshal.ReadInt16(variant, 8)),     // VT_UI2
        19 or 23 => unchecked((uint)Marshal.ReadInt32(variant, 8)), // VT_UI4 / VT_UINT
        20 => Marshal.ReadInt64(variant, 8),                        // VT_I8
        21 => unchecked((long)(ulong)Marshal.ReadInt64(variant, 8)),// VT_UI8
        _ => throw new NotSupportedException($"Unsupported VARIANT type for an enum constant: 0x{vt:X4}.")
    };
}

internal void GenerateEnum(ITypeInfo typeInfo, Action<string> AppendLine) {
    typeInfo.GetDocumentation(-1, out string enumName, out _, out _, out _);
    using var pAttrLease = TypeInfoDescriptor.TypeAttributes(typeInfo);
    nint pAttr = pAttrLease.Pointer;
    TYPEATTR attr = Marshal.PtrToStructure<TYPEATTR>(pAttr);

    string cleanEnumName = GetBaseName(enumName);
    AppendLine($"public enum {Sanitize(cleanEnumName)} : int {{");

    for (int i = 0; i < attr.cVars; i++) {
        using var pVarDescLease = TypeInfoDescriptor.Variable(typeInfo, i);
        nint pVarDesc = pVarDescLease.Pointer;
        VARDESC varDesc = Marshal.PtrToStructure<VARDESC>(pVarDesc);
        typeInfo.GetDocumentation(varDesc.memid, out string varName, out _, out _, out _);
        long rawLong = ReadEnumConstant(varDesc.desc.lpvarValue);
        int safeInt = unchecked((int)rawLong);

        AppendLine($"    {Sanitize(varName)} = {safeInt},");
    }

    AppendLine("}");
    AppendLine("");
}
}