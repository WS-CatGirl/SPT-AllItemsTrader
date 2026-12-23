using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace FurinaTrader.Server;

/// <summary>
/// Shared signature helpers for Harmony target discovery and readable status logs.
/// </summary>
internal static class PatchDiagnostics
{
    public static string Describe(MethodInfo method)
    {
        var parameters = method.GetParameters()
            .Select(p => p.ParameterType.FullName ?? p.ParameterType.Name);
        return $"{method.DeclaringType?.FullName ?? "?"}.{method.Name}({string.Join(", ", parameters)})";
    }

    public static MethodInfo RequireMethod(
        Type type,
        string name,
        Type[]? parameterTypes = null)
    {
        var method = parameterTypes is null
            ? AccessTools.Method(type, name)
            : AccessTools.Method(type, name, parameterTypes);
        if (method is null)
        {
            throw new MissingMethodException(
                type.FullName,
                name + (parameterTypes is null
                    ? ""
                    : "(" + string.Join(", ", parameterTypes.Select(t => t.Name)) + ")"));
        }

        return method;
    }

    public static void RequireParameterNames(MethodInfo method, params string[] expectedParameterNames)
    {
        var actual = method.GetParameters();
        if (actual.Length != expectedParameterNames.Length ||
            actual.Where((parameter, index) => parameter.Name != expectedParameterNames[index]).Any())
        {
            var actualSignature = string.Join(", ", actual.Select(p => $"{p.ParameterType.Name} {p.Name}"));
            throw new MissingMethodException(
                method.DeclaringType?.FullName,
                $"{method.Name} parameter names changed (expected: {string.Join(", ", expectedParameterNames)}; actual: {actualSignature})");
        }
    }
}

internal sealed record PatchInstallResult(
    string Name,
    bool Enabled,
    string Target,
    string? Error)
{
    public override string ToString() => Enabled
        ? $"{Name}=OK[{Target}]"
        : $"{Name}=DEGRADED[{Target}] ({Error})";
}
