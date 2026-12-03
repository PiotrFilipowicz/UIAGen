//------------------------------------------------------------------------------
// <copyright file="CliApplication.cs" company="Piotr Filipowicz">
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
using System.Reflection;

namespace UiaAdapter;

internal sealed class CliApplication {
    private readonly IConsoleReporter _reporter;

    internal CliApplication(IConsoleReporter? reporter = null) => _reporter = reporter ?? new ConsoleReporter();

    internal int Run(string[] args) {
        if (!CommandLineParser.TryParse(args, out CommandLineOptions options, out string? parseError)) {
            _reporter.PrintUsage(parseError);
            return 2;
        }
        if (options.ShowHelp) {
            _reporter.PrintUsage();
            return 0;
        }
        if (options.ShowVersion) {
            _reporter.WriteLine(GetVersion());
            return 0;
        }
        if (!GenerationRequestFactory.TryCreate(options, out GenerationRequest request, out string? requestError)) {
            _reporter.PrintUsage(requestError);
            return 2;
        }

        bool succeeded = request.Operation == GenerationOperation.RegisteredLibraries
            ? ProgramHelpers.GenerateAllAdapters(request.OutputFolder, request.AdapterName,
                request.FolderFilters, request.ListOnly, request.Compile)
            : ProgramHelpers.GenerateAdapter(ToArray(request.Modules), request.OutputFolder,
                request.AdapterName!, request.Compile, request.ListOnly);

        if (!succeeded)
            return 1;
        if (!request.ListOnly) {
            string message = request.AdapterName is null
                ? $"Adapters generated successfully in {request.OutputFolder}"
                : $"Adapter generated successfully: {request.AdapterName} in {request.OutputFolder}";
            _reporter.Success(message);
        }
        return 0;
    }

    private static string[] ToArray(System.Collections.Generic.IReadOnlyList<string> values) {
        if (values is string[] array)
            return array;
        var result = new string[values.Count];
        for (int i = 0; i < values.Count; i++)
            result[i] = values[i];
        return result;
    }

    private static string GetVersion() {
        string? infoVersion = typeof(CliApplication).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrEmpty(infoVersion)) {
            int plusIndex = infoVersion.IndexOf('+');
            return plusIndex >= 0 ? infoVersion[..plusIndex] : infoVersion;
        }
        Version? version = typeof(CliApplication).Assembly.GetName().Version;
        return version is null ? "1.0.0" : $"{version.Major}.{version.Minor}.{version.Build}";
    }
}
