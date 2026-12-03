using System;
using System.Collections.Generic;

namespace UiaAdapter;

internal enum GenerationMode {
    Explicit,
    All,
    MicrosoftOffice,
    MicrosoftOfficeAll,
    Adobe,
    AutoCad
}

internal sealed record CommandLineOptions(
    bool ShowHelp,
    bool ShowVersion,
    GenerationMode Mode,
    bool ListOnly,
    bool Compile,
    IReadOnlyList<string> Positional,
    IReadOnlyList<string> FolderFilters);
