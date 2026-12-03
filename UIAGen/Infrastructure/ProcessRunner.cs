//------------------------------------------------------------------------------
// <copyright file="ProcessRunner.cs" company="Piotr Filipowicz">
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
using System.Diagnostics;
using System.Threading.Tasks;

namespace UiaAdapter;

internal readonly record struct ProcessResult(int ExitCode, string StandardOutput, string StandardError) {
    internal bool Succeeded => ExitCode == 0;
}

internal interface IProcessRunner {
    ProcessResult Run(string fileName, string arguments, string workingDirectory);
}

internal sealed class DotnetProcessRunner : IProcessRunner {
    public ProcessResult Run(string fileName, string arguments, string workingDirectory) {
        var startInfo = new ProcessStartInfo {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        startInfo.Environment["DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER"] = "1";

        using Process? process = Process.Start(startInfo);
        if (process == null)
            return new(-1, string.Empty, $"Failed to start '{fileName} {arguments}'.");

        Task<string> stdout = process.StandardOutput.ReadToEndAsync();
        Task<string> stderr = process.StandardError.ReadToEndAsync();
        Task.WaitAll(stdout, stderr);
        process.WaitForExit();
        return new(process.ExitCode, stdout.Result, stderr.Result);
    }
}
