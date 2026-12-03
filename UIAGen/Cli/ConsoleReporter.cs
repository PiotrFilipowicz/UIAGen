//------------------------------------------------------------------------------
// <copyright file="ConsoleReporter.cs" company="Piotr Filipowicz">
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

namespace UiaAdapter;

internal interface IConsoleReporter {
    void Error(string message);
    void Success(string message);
    void WriteLine(string message = "");
    void PrintUsage(string? error = null);
}

internal sealed class ConsoleReporter : IConsoleReporter {
    public void Error(string message) => WriteColored(message, ConsoleColor.Red, error: true);
    public void Success(string message) => WriteColored(message, ConsoleColor.Green, error: false);
    public void WriteLine(string message = "") => Console.WriteLine(message);

    public void PrintUsage(string? error = null) {
        if (!string.IsNullOrWhiteSpace(error))
            WriteColored(error, ConsoleColor.Red, error: false);
        Console.WriteLine("Usage: uiagen {modules|-mso|-adobe|-acad|-msoall} [outputFolder] [className] [-list] [-compile]");
        Console.WriteLine("       uiagen -all [outputFolder] [-filter folderlist] [-list] [-compile]");
        Console.WriteLine("       uiagen {-h|--help|-v|--version}");
        Console.WriteLine("       modules is a comma-separated list of .tlb, .exe, .dll, ProgID, CLSID, TypeLib, or Interface names.");
        Console.WriteLine("       -mso: Generate an adapter for the standard Microsoft Office applications.");
        Console.WriteLine("       -msoall: Generate a combined adapter from registered Microsoft Office libraries.");
        Console.WriteLine("       -adobe: Generate a combined adapter from registered Adobe libraries.");
        Console.WriteLine("       -acad: Generate a combined adapter from registered Autodesk libraries.");
        Console.WriteLine("       -all: Generate adapters for all registered type libraries.");
        Console.WriteLine("       -filter folderlist: Restrict -all discovery to servers inside the specified folders.");
        Console.WriteLine("       -list: List resolved libraries without generating code.");
        Console.WriteLine("       -compile: Build generated adapter projects in Release configuration.");
    }

    private static void WriteColored(string message, ConsoleColor color, bool error) {
        Console.ForegroundColor = color;
        if (error)
            Console.Error.WriteLine(message);
        else
            Console.WriteLine(message);
        Console.ResetColor();
    }
}
