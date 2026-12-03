//------------------------------------------------------------------------------
// <copyright file="ApplicationProfileResolver.cs" company="Piotr Filipowicz">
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

internal readonly record struct ApplicationProfileContext(
    string? TypeLibraryName,
    string AdapterClassName,
    string RootNamespace);

internal interface IApplicationProfile {
    string Key { get; }
    bool AppliesTo(ApplicationProfileContext context);
}

internal static class ApplicationProfileResolver {
    private static readonly IApplicationProfile[] Profiles = [
        new MsFormsProfile(), new AutoCadProfile(), new AdobeProfile(), new OfficeProfile()
    ];

    internal static string? Resolve(string? typeLibName, string adapterClassName, string rootNamespace) {
        var context = new ApplicationProfileContext(typeLibName, adapterClassName, rootNamespace);
        foreach (IApplicationProfile profile in Profiles) {
            if (profile.AppliesTo(context))
                return profile.Key;
        }
        return null;
    }

    private sealed class MsFormsProfile : IApplicationProfile {
        public string Key => "MSForms";
        public bool AppliesTo(ApplicationProfileContext context) => context.TypeLibraryName is "MSForms";
    }

    private sealed class AutoCadProfile : IApplicationProfile {
        public string Key => "AutoCAD";
        public bool AppliesTo(ApplicationProfileContext context) =>
            context.TypeLibraryName is "AutoCAD" or "AXDBLib" ||
            context.AdapterClassName.Equals("AutoCAD", StringComparison.OrdinalIgnoreCase) ||
            context.RootNamespace.Contains("AutoCAD", StringComparison.OrdinalIgnoreCase);
    }

    private sealed class AdobeProfile : IApplicationProfile {
        public string Key => "Adobe";
        public bool AppliesTo(ApplicationProfileContext context) =>
            context.AdapterClassName.Equals("Adobe", StringComparison.OrdinalIgnoreCase) ||
            context.RootNamespace.Contains("Adobe", StringComparison.OrdinalIgnoreCase) ||
            context.TypeLibraryName is "Acrobat" or "AcrobatAccessLib" or "AcroPDFLib" or "AFORMAUTLib"
                or "Illustrator" or "InCopy" or "InDesign" or "Photoshop"
                or "PDFMAKERAPILib" or "AdobePDFMakerX" or "SendAsLinkX";
    }

    private sealed class OfficeProfile : IApplicationProfile {
        public string Key => "Office";
        public bool AppliesTo(ApplicationProfileContext context) =>
            IsOffice(context.TypeLibraryName) ||
            context.RootNamespace.Contains("Office", StringComparison.OrdinalIgnoreCase) ||
            IsOffice(context.AdapterClassName);

        private static bool IsOffice(string? value) =>
            value is "Office" or "Word" or "Excel" or "PowerPoint" or "Access" or "Outlook" or "ADODB" or "DAO" or "VBIDE";
    }
}
