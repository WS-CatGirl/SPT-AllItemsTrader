using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace FurinaTrader.Client;

internal static class PatchDiagnostics
{
    public static string Describe(MethodInfo method)
    {
        var parameters = method.GetParameters()
            .Select(p => p.ParameterType.FullName ?? p.ParameterType.Name);
        return $"{method.DeclaringType?.FullName ?? "?"}.{method.Name}({string.Join(", ", parameters)})";
    }

    public static MethodInfo RequireMethod(Type type, string name, Type[]? parameterTypes = null)
    {
        var method = parameterTypes is null
            ? AccessTools.Method(type, name)
            : AccessTools.Method(type, name, parameterTypes);
        if (method is null)
        {
            throw new MissingMethodException(type.FullName, name);
        }

        return method;
    }
}

internal sealed class PatchInstallResult
{
    public string Name { get; }
    public bool Enabled { get; }
    public string Target { get; }
    public string? Error { get; }

    public PatchInstallResult(string name, bool enabled, string target, string? error)
    {
        Name = name;
        Enabled = enabled;
        Target = target;
        Error = error;
    }

    public override string ToString() => Enabled
        ? $"{Name}=OK[{Target}]"
        : $"{Name}=DEGRADED[{Target}] ({Error})";
}
