//------------------------------------------------------------------------------
// <copyright file="CommandLineParser.cs" company="Piotr Filipowicz">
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

internal static class CommandLineParser {
    internal static bool TryParse(string[] args, out CommandLineOptions options, out string? error) {
        options = new(false, false, GenerationMode.Explicit, false, false, Array.Empty<string>(), Array.Empty<string>());
        error = null;
        if (args.Length == 0) {
            error = "Error: Expected at least 1 argument.";
            return false;
        }

        bool showHelp = false;
        bool showVersion = false;
        bool listOnly = false;
        bool compile = false;
        GenerationMode? mode = null;
        var positional = new List<string>();
        string[] folderFilters = Array.Empty<string>();

        for (int i = 0; i < args.Length; i++) {
            string current = args[i].Trim();
            if (current.Length == 0) {
                error = "Error: Empty argument.";
                return false;
            }

            string lower = current.ToLowerInvariant();
            if (lower is "-h" or "--help" or "/?" or "/h" or "/help") {
                showHelp = true;
            }
            else if (lower is "-v" or "--version" or "/v" or "/version") {
                showVersion = true;
            }
            else if (lower is "-all" or "--all") {
                if (!TrySetMode(ref mode, GenerationMode.All, out error)) return false;
            }
            else if (lower is "-mso" or "--mso") {
                if (!TrySetMode(ref mode, GenerationMode.MicrosoftOffice, out error)) return false;
            }
            else if (lower is "-msoall" or "--msoall") {
                if (!TrySetMode(ref mode, GenerationMode.MicrosoftOfficeAll, out error)) return false;
            }
            else if (lower is "-adobe" or "--adobe") {
                if (!TrySetMode(ref mode, GenerationMode.Adobe, out error)) return false;
            }
            else if (lower is "-acad" or "--acad") {
                if (!TrySetMode(ref mode, GenerationMode.AutoCad, out error)) return false;
            }
            else if (lower is "-list" or "--list") {
                listOnly = true;
            }
            else if (lower is "-compile" or "--compile") {
                compile = true;
            }
            else if (lower is "-filter" or "--filter") {
                if (i + 1 >= args.Length) {
                    error = "Error: Missing folderlist argument after -filter.";
                    return false;
                }
                string raw = args[++i];
                if (!TryParseCommaSeparatedList(raw, out folderFilters)) {
                    error = $"Error: Invalid folderlist format '{raw}'.";
                    return false;
                }
            }
            else if (current.StartsWith("-", StringComparison.Ordinal)) {
                error = $"Error: Unknown option '{current}'.";
                return false;
            }
            else {
                positional.Add(current);
            }
        }

        if (showHelp || showVersion) {
            options = new(showHelp, showVersion, mode ?? GenerationMode.Explicit, listOnly, compile, positional, folderFilters);
            return true;
        }

        if (listOnly && compile) {
            error = "Error: -compile cannot be combined with -list.";
            return false;
        }

        options = new(showHelp, showVersion, mode ?? GenerationMode.Explicit, listOnly, compile, positional, folderFilters);
        return true;
    }

    private static bool TrySetMode(ref GenerationMode? current, GenerationMode requested, out string? error) {
        if (current.HasValue && current.Value != requested) {
            error = "Error: Options -all, -mso, -msoall, -adobe, and -acad are mutually exclusive.";
            return false;
        }
        current = requested;
        error = null;
        return true;
    }

    internal static bool TryParseCommaSeparatedList(string argument, out string[] items) {
        items = Array.Empty<string>();
        var names = new List<string>();
        ReadOnlySpan<char> remaining = argument.AsSpan().TrimStart();
        while (!remaining.IsEmpty) {
            ReadOnlySpan<char> name;
            if (remaining[0] == '\"') {
                int closingQuote = remaining[1..].IndexOf('\"');
                if (closingQuote < 0)
                    return false;
                name = remaining.Slice(1, closingQuote);
                remaining = remaining[(closingQuote + 2)..].TrimStart();
            }
            else {
                int separator = remaining.IndexOf(',');
                if (separator < 0)
                    separator = remaining.Length;
                name = remaining[..separator].TrimEnd();
                remaining = remaining[separator..];
                if (name.Contains('\"'))
                    return false;
            }

            if (name.Trim().IsEmpty)
                return false;
            names.Add(name.ToString());
            if (remaining.IsEmpty) {
                items = names.ToArray();
                return true;
            }
            if (remaining[0] != ',')
                return false;
            remaining = remaining[1..].TrimStart();
        }
        return false;
    }
}
