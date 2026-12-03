//------------------------------------------------------------------------------
// <copyright file="GenerationRequestFactory.cs" company="Piotr Filipowicz">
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
using System.IO;

namespace UiaAdapter;

internal static class GenerationRequestFactory {
    private static readonly string ProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
    private static readonly string ProgramFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

    internal static bool TryCreate(CommandLineOptions options, out GenerationRequest request, out string? error) {
        request = null!;
        error = null;

        if (options.FolderFilters.Count > 0 && options.Mode != GenerationMode.All) {
            error = "Error: -filter can only be used with -all.";
            return false;
        }

        return options.Mode switch {
            GenerationMode.All => TryCreateRegistered(options, null, options.FolderFilters, allowDefaultName: true, out request, out error),
            GenerationMode.MicrosoftOfficeAll => TryCreateRegistered(options, "MSOfficeAdapter", OfficeFolders(), allowDefaultName: false, out request, out error),
            GenerationMode.Adobe => TryCreateRegistered(options, "AdobeAdapter", AdobeFolders(), allowDefaultName: false, out request, out error),
            GenerationMode.AutoCad => TryCreateRegistered(options, "AutoCADAdapter", AutoCadFolders(), allowDefaultName: false, out request, out error),
            GenerationMode.MicrosoftOffice => TryCreateExplicit(options, MicrosoftOfficeModules(), "MSOfficeAdapter", out request, out error),
            _ => TryCreateExplicit(options, null, null, out request, out error)
        };
    }

    private static bool TryCreateRegistered(CommandLineOptions options, string? defaultName, IReadOnlyList<string> filters,
        bool allowDefaultName, out GenerationRequest request, out string? error) {
        request = null!;
        error = null;
        int maximumArguments = allowDefaultName ? 1 : 2;
        if (options.Positional.Count > maximumArguments) {
            error = $"Error: Unexpected positional argument '{options.Positional[maximumArguments]}'.";
            return false;
        }

        string? outputFolder = options.Positional.Count > 0 ? Path.GetFullPath(options.Positional[0]) : null;
        if (!options.ListOnly && string.IsNullOrWhiteSpace(outputFolder)) {
            error = "Error: Missing outputFolder argument.";
            return false;
        }

        string? adapterName = !allowDefaultName && options.Positional.Count > 1
            ? options.Positional[1]
            : defaultName;
        request = new(GenerationOperation.RegisteredLibraries, Array.Empty<string>(), outputFolder,
            adapterName, filters, options.Compile, options.ListOnly);
        return true;
    }

    private static bool TryCreateExplicit(CommandLineOptions options, IReadOnlyList<string>? predefinedModules,
        string? defaultAdapterName, out GenerationRequest request, out string? error) {
        request = null!;
        error = null;
        int position = 0;
        IReadOnlyList<string> modules;

        if (predefinedModules is not null) {
            modules = predefinedModules;
        }
        else {
            if (options.Positional.Count == 0) {
                error = "Error: Expected module list or mode option (-mso, -msoall, -adobe, -acad, -all).";
                return false;
            }
            if (!CommandLineParser.TryParseCommaSeparatedList(options.Positional[position++], out string[] parsedModules)) {
                error = $"Error: Invalid module list '{options.Positional[0]}'.";
                return false;
            }
            modules = parsedModules;
        }

        string? outputFolder = position < options.Positional.Count
            ? Path.GetFullPath(options.Positional[position++])
            : null;
        if (!options.ListOnly && string.IsNullOrWhiteSpace(outputFolder)) {
            error = "Error: Missing outputFolder argument.";
            return false;
        }

        string? adapterName = defaultAdapterName;
        if (position < options.Positional.Count)
            adapterName = options.Positional[position++];
        if (position < options.Positional.Count) {
            error = $"Error: Unexpected positional argument '{options.Positional[position]}'.";
            return false;
        }
        if (!options.ListOnly && string.IsNullOrWhiteSpace(adapterName)) {
            error = "Error: Missing className argument for explicit module list.";
            return false;
        }

        request = new(GenerationOperation.ExplicitModules, modules, outputFolder,
            adapterName ?? "PreviewAdapter", Array.Empty<string>(), options.Compile, options.ListOnly);
        return true;
    }

    private static string[] MicrosoftOfficeModules() => [
        "Word.Application", "Excel.Application", "PowerPoint.Application", "Access.Application", "Outlook.Application"
    ];

    private static string[] OfficeFolders() => [
        $@"{ProgramFiles}\Microsoft Office", $@"{ProgramFilesX86}\Microsoft Office",
        $@"{ProgramFiles}\Common Files\Microsoft Shared", $@"{ProgramFilesX86}\Common Files\Microsoft Shared"
    ];

    private static string[] AdobeFolders() => [
        $@"{ProgramFiles}\Adobe", $@"{ProgramFilesX86}\Adobe",
        $@"{ProgramFiles}\Common Files\Adobe", $@"{ProgramFilesX86}\Common Files\Adobe"
    ];

    private static string[] AutoCadFolders() => [
        $@"{ProgramFiles}\Autodesk", $@"{ProgramFilesX86}\Autodesk",
        $@"{ProgramFiles}\Common Files\Autodesk Shared", $@"{ProgramFilesX86}\Common Files\Autodesk Shared"
    ];
}
