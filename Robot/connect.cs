using System;
using System.IO;

namespace SystemLogin.RobotScripts;

public static class RobotScriptCatalog
{
    public static string SorterColorPath =>
        Path.Combine(AppContext.BaseDirectory, "Robot", "Programs", "sorterColor1.cs");

    public static string LoadSorterColor() =>
        File.ReadAllText(SorterColorPath) + Environment.NewLine;
}
