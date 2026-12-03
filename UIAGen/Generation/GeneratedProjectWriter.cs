//------------------------------------------------------------------------------
// <copyright file="GeneratedProjectWriter.cs" company="Piotr Filipowicz">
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
using System.Reflection;
using System.Text;

namespace UiaAdapter;

internal sealed class GeneratedProjectWriter {
    private static readonly string[] RuntimeSourceNames = [
        "Polyfill.cs", "ComBehavior.cs", "ComContracts.cs", "ComStubOps.cs", "ComStubOps.Variants.cs", "VariantCodec.cs"
    ];

    internal void WriteRuntimeSources(string outputDirectory) {
        foreach (string fileName in RuntimeSourceNames) {
            string resourceName = $"UiaAdapter.Runtimes.{fileName}";
            string targetName = $"Runtime.{fileName}";
            using StreamReader reader = OpenResource(resourceName);
            WriteGeneratedStream(reader, Path.Combine(outputDirectory, targetName), LicenseHeader(targetName), null);
        }
    }

    internal void WriteGeneratedSource(StringBuilder source, string outputDirectory, string prefixName, string fileSuffix) {
        using var reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(source.ToString())));
        string fileName = $"Generated.UIA.{prefixName}.{fileSuffix}";
        WriteGeneratedStream(reader, Path.Combine(outputDirectory, fileName), LicenseHeader(fileName), "}");
    }

    internal string EnsureProjectFile(string outputDirectory, string projectName) {
        string projectFilePath = Path.Combine(outputDirectory, projectName);
        if (File.Exists(projectFilePath)) {
            Console.WriteLine($"Project file '{projectName}' already exists in '{outputDirectory}'. Skipping creation.");
            return projectFilePath;
        }

        File.WriteAllText(projectFilePath, """
            <Project Sdk="Microsoft.NET.Sdk">
                <PropertyGroup>
                    <TargetFrameworks>net8.0;netstandard2.0</TargetFrameworks>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <PlatformTarget>x64</PlatformTarget>
                    <Platforms>x64</Platforms>
                    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
                    <Nullable>enable</Nullable>
                    <LangVersion>latest</LangVersion>
                    <EnableDefaultCompileItems>true</EnableDefaultCompileItems>
                    <DebugType>full</DebugType>
                </PropertyGroup>
                <PropertyGroup Condition="'$(TargetFramework)' != 'netstandard2.0'">
                    <IsAotCompatible>true</IsAotCompatible>
                    <EnableTrimAnalyzer>true</EnableTrimAnalyzer>
                    <EnableAotAnalyzer>true</EnableAotAnalyzer>
                </PropertyGroup>
                <ItemGroup Condition="'$(TargetFramework)' == 'netstandard2.0'">
                    <PackageReference Include="System.Reflection.Metadata" Version="8.0.0" />
                </ItemGroup>
            </Project>
            """);
        return projectFilePath;
    }

    private static StreamReader OpenResource(string resourceName) {
        Stream stream = typeof(UiaAdapterWrapper).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded source not found: {resourceName}.");
        return new StreamReader(stream);
    }

    private static void WriteGeneratedStream(StreamReader reader, string targetPath, string header, string? closingLine) {
        using TextWriter writer = File.CreateText(targetPath);
        writer.Write(header);
        if (Path.GetFileName(targetPath).StartsWith("Generated.UIA.", StringComparison.Ordinal)) {
            writer.WriteLine();
            writer.WriteLine("#nullable disable");
        }

        bool headerRead = false;
        bool templateBlock = false;
        bool templateBlockEnded = false;
        while (reader.ReadLine() is string line) {
            if (!headerRead) {
                if (line.StartsWith("//", StringComparison.Ordinal) || string.IsNullOrWhiteSpace(line))
                    continue;
                headerRead = true;
            }
            if (!templateBlock && line.StartsWith("#if UIA_ADAPTER_TEMPLATE", StringComparison.Ordinal)) {
                templateBlock = true;
                continue;
            }
            if (!templateBlockEnded && templateBlock) {
                if (line.StartsWith("#endif", StringComparison.Ordinal))
                    templateBlockEnded = true;
                continue;
            }
            writer.WriteLine(line);
        }
        if (closingLine is not null)
            writer.WriteLine(closingLine);
    }

    private static string LicenseHeader(string fileName) => $$"""
        //------------------------------------------------------------------------------
        // <copyright file="{{fileName}}" company="Piotr Filipowicz">
        //     Copyright (c) 2026 Piotr Filipowicz. All rights reserved.
        //     Licensed under GNU LGPL v3 with Code Generation Exception.
        // </copyright>
        // <security>
        //     Integrity Notice: Official commits, tags, and release artifacts of this
        //     project are cryptographically signed.
        // </security>
        //------------------------------------------------------------------------------

        """;
}
