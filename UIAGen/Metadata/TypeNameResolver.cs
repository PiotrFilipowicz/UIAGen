using System.Collections.Generic;

namespace UiaAdapter;

internal sealed class TypeNameResolver {
    private readonly string _adapterNamespace;
    private readonly HashSet<string> _interfaces;
    private readonly HashSet<string> _enums;
    private readonly HashSet<string> _externalInterfaces;
    private readonly HashSet<string> _externalEnums;

    internal TypeNameResolver(string adapterNamespace, HashSet<string> interfaces, HashSet<string> enums,
        HashSet<string> externalInterfaces, HashSet<string> externalEnums) {
        _adapterNamespace = adapterNamespace;
        _interfaces = interfaces;
        _enums = enums;
        _externalInterfaces = externalInterfaces;
        _externalEnums = externalEnums;
    }

    internal string Resolve(string typeName) => CanonicalTypeNames.Resolve(typeName, _adapterNamespace,
        _interfaces, _enums, _externalInterfaces, _externalEnums);

    internal ComType Parse(string typeName) => ComType.FromCSharpName(Resolve(typeName));
}
