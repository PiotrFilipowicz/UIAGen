//------------------------------------------------------------------------------
// <copyright file="AdapterCompiler.cs" company="Piotr Filipowicz">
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
using System.IO;

namespace UiaAdapter;

internal sealed class AdapterCompiler {
    private readonly IProcessRunner _processRunner;
    private readonly IConsoleReporter _reporter;

    internal AdapterCompiler(IProcessRunner? processRunner = null, IConsoleReporter? reporter = null) {
        _processRunner = processRunner ?? new DotnetProcessRunner();
        _reporter = reporter ?? new ConsoleReporter();
    }

    internal bool Compile(string projectFilePath, string destinationFolder) {
        string projectDirectory = Path.GetDirectoryName(projectFilePath)
            ?? throw new InvalidOperationException($"Cannot determine project directory for '{projectFilePath}'.");
        string assemblyName = Path.GetFileNameWithoutExtension(projectFilePath);

        ProcessResult restore = _processRunner.Run("dotnet", $"restore \"{projectFilePath}\" /nodeReuse:false", projectDirectory);
        if (!ReportFailure(restore, $"restore adapter '{assemblyName}'"))
            return false;

        ProcessResult build = _processRunner.Run("dotnet",
            $"build \"{projectFilePath}\" -c Release --no-restore -p:UseSharedCompilation=false /nodeReuse:false",
            projectDirectory);
        if (!ReportFailure(build, $"compile adapter '{assemblyName}.dll'"))
            return false;

        string builtDllPath = Path.Combine(projectDirectory, "bin", "Release", "net8.0", $"{assemblyName}.dll");
        if (!File.Exists(builtDllPath)) {
            _reporter.Error($"Compiled assembly not found at expected path: '{builtDllPath}'.");
            return false;
        }

        Directory.CreateDirectory(destinationFolder);
        File.Copy(builtDllPath, Path.Combine(destinationFolder, $"{assemblyName}.dll"), overwrite: true);
        _reporter.Success($"Successfully compiled adapter '{assemblyName}.dll' in: {destinationFolder}");
        _reporter.WriteLine();
        return true;
    }

    private bool ReportFailure(ProcessResult result, string operation) {
        if (result.Succeeded)
            return true;
        _reporter.Error($"Failed to {operation} (exit code {result.ExitCode}):");
        if (!string.IsNullOrWhiteSpace(result.StandardOutput))
            Console.Error.WriteLine(result.StandardOutput.TrimEnd());
        if (!string.IsNullOrWhiteSpace(result.StandardError))
            Console.Error.WriteLine(result.StandardError.TrimEnd());
        _reporter.WriteLine();
        return false;
    }
}
