using System;
using System.IO;
using System.Linq;
using SystemLogin.Domain;

namespace SystemLogin.RobotScripts;

public static class SorterColorScriptBuilder
{
    public static string Build(SorterColorOptions options)
    {
        var path = RobotScriptCatalog.SorterColorPath;
        if (!File.Exists(path))
            throw new FileNotFoundException("SorterColor URScript not found.", path);

        var script = File.ReadAllText(path);

        script = ReplaceBoolean(script, "SortBlueToOrder", options.SortBlueToOrder);
        script = ReplaceBoolean(script, "SortRedToOrder", options.SortRedToOrder);
        script = ReplaceBoolean(script, "SortGreenToOrder", options.SortGreenToOrder);
        script = ReplaceBoolean(script, "SortYellowToOrder", options.SortYellowToOrder);

        if (!string.IsNullOrWhiteSpace(options.OrderDropPoseOverride))
            script = ReplacePose(script, "OrderDropPose", options.OrderDropPoseOverride!);

        if (!string.IsNullOrWhiteSpace(options.ResortDropPoseOverride))
            script = ReplacePose(script, "ResortDropPose", options.ResortDropPoseOverride!);

        return script + Environment.NewLine;
    }

    private static string ReplaceBoolean(string script, string variableName, bool value)
    {
        var token = $"global {variableName}=";
        var index = script.IndexOf(token, StringComparison.Ordinal);
        if (index < 0)
            throw new InvalidOperationException($"Variable '{variableName}' not found in script.");

        var endOfLine = script.IndexOf('\n', index);
        if (endOfLine < 0) endOfLine = script.Length;

        var startValue = index + token.Length;
        var newValue = value ? "True" : "False";
        return script[..startValue] + newValue + script[endOfLine..];
    }

    private static string ReplacePose(string script, string variableName, string poseExpression)
    {
        var token = $"global {variableName}=";
        var index = script.IndexOf(token, StringComparison.Ordinal);
        if (index < 0)
            throw new InvalidOperationException($"Variable '{variableName}' not found in script.");

        var endOfLine = script.IndexOf('\n', index);
        if (endOfLine < 0) endOfLine = script.Length;

        return script[..(index + token.Length)] + poseExpression + script[endOfLine..];
    }
}

public sealed record SorterColorOptions(
    bool SortBlueToOrder,
    bool SortRedToOrder,
    bool SortGreenToOrder,
    bool SortYellowToOrder)
{
    public string? OrderDropPoseOverride { get; init; }
    public string? ResortDropPoseOverride { get; init; }

    public static SorterColorOptions FromOrder(SortingOrder order)
    {
        var colors = order.Items;
        return new SorterColorOptions(
            colors.Any(i => i.Color == BlockColor.Blue),
            colors.Any(i => i.Color == BlockColor.Red),
            colors.Any(i => i.Color == BlockColor.Green),
            colors.Any(i => i.Color == BlockColor.Yellow));
    }
}
