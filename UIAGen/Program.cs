//------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Piotr Filipowicz">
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
using UiaAdapter;

internal static class Program {
    [STAThread]
    private static void Main(string[] args) {
        try {
            Environment.ExitCode = new CliApplication().Run(args);
        }
        catch (Exception exception) {
            Console.Error.WriteLine($"Generation failed: {exception}");
            Environment.ExitCode = 1;
        }
    }
}