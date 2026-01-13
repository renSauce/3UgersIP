// Program.cs
// .NET 6/7 Console App
// Opdateret: RobotIp = 172.20.254.206, Waypoints fra sorter.cs (se filcite). :contentReference[oaicite:1]{index=1}

using System;
using System.Net.Sockets;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Security;

namespace UrSorter
{
    class Program
    {
        // --- Konfiguration: tilpas til jeres installation ---
        static class Config
        {
            public static string RobotIp = "172.20.254.206";        // OPDATERET: UR IP som du angav
            public static int RobotPort = 30002;                  // URScript port
            // OnRobot / Eyes XML-RPC URL beholdt fra sorter.cs (ændr hvis nødvendig)
            public static string OnrobotXmlRpcUrl = "http://172.20.254.106:41414";

            public static double PickApproachOffset = 0.08;      // m over pick for approach
            public static double PickupZ = 0.05;                 // nominal pickup Z
            public static double AssemblyBaseX = 0.30;           // example assembly location base
            public static double AssemblyBaseY = 0.00;
            public static double AssemblySpacing = 0.05;         // offset mellem samlede emner

            // Waypoints hentet fra sorter.cs (direkte copy). Kilde: sorter.cs. :contentReference[oaicite:2]{index=2}
            public static double[] Waypoint1 = { 0.269878108705, -0.645307609897, 0.359742709291, 2.070061567284, 0.030505652058, 0.004354482218 };
            public static double[] Waypoint1_q = { -0.589611832295553, -2.6837407551207484, 0.013413254414693654, -0.4288059037974854, 0.6173612475395203, 3.0978298187154785 };
            public static double[] Waypoint2 = { 0.347036203791, -0.406705469415, -0.117174798730, -3.112408844798, 0.004248072513, -0.053327000923 };
            public static double[] Waypoint3 = { -0.206331968965, -0.497838673522, -0.064026522761, -2.613660637500, 1.335120535459, -0.025721254140 };
        }

        // Enkel struktur til pose
        public record Pose(double X, double Y, double Z, double Rx, double Ry, double Rz)
        {
            public override string ToString() => $"p[{X:F6},{Y:F6},{Z:F6},{Rx:F6},{Ry:F6},{Rz:F6}]";
        }

        // --- UR client (sendscript via socket) ---
        public class UrScriptClient : IDisposable
        {
            private readonly string _ip;
            private readonly int _port;
            public UrScriptClient(string ip, int port = 30002) { _ip = ip; _port = port; }

            public void SendScript(string script)
            {
                using var tcp = new TcpClient();
                tcp.Connect(_ip, _port);
                using var ns = tcp.GetStream();
                var data = Encoding.ASCII.GetBytes(script + "\n");
                ns.Write(data, 0, data.Length);
                Thread.Sleep(50);
            }

            public void Dispose() { }
        }

        // --- OnRobot / Eyes XML-RPC client (simpel) ---
        public class OnrobotClient
        {
            private readonly HttpClient _http = new();
            private readonly string _baseUrl;
            public OnrobotClient(string baseUrl) { _baseUrl = baseUrl.TrimEnd('/'); }

            private async Task<string> XmlRpcCallAsync(string methodName, params (string xmlType, string value)[] parameters)
            {
                var sb = new StringBuilder();
                sb.Append("<?xml version=\"1.0\"?>");
                sb.Append("<methodCall>");
                sb.Append($"<methodName>{SecurityElement.Escape(methodName)}</methodName>");
                if (parameters != null && parameters.Length > 0)
                {
                    sb.Append("<params>");
                    foreach (var p in parameters)
                    {
                        sb.Append("<param><value>");
                        sb.Append($"<{p.xmlType}>{SecurityElement.Escape(p.value)}</{p.xmlType}>");
                        sb.Append("</value></param>");
                    }
                    sb.Append("</params>");
                }
                sb.Append("</methodCall>");
                var content = new StringContent(sb.ToString(), Encoding.UTF8, "text/xml");
                var resp = await _http.PostAsync(_baseUrl, content);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadAsStringAsync();
            }

            private static int ParseFirstIntFromXmlRpcResponse(string xml)
            {
                try
                {
                    var doc = new XmlDocument();
                    doc.LoadXml(xml);
                    var intNode = doc.SelectSingleNode("//int") ?? doc.SelectSingleNode("//i4");
                    if (intNode != null && int.TryParse(intNode.InnerText, out int v)) return v;
                    foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(xml, @"-?\d+"))
                        if (int.TryParse(m.Value, out int v2)) return v2;
                }
                catch { }
                return 0;
            }

            private static Pose? ParsePoseFromXmlRpcResponse(string xml)
            {
                try
                {
                    var matches = System.Text.RegularExpressions.Regex.Matches(xml, @"-?\d+(\.\d+)?([eE][-+]?\d+)?");
                    if (matches.Count >= 6)
                    {
                        double[] vals = new double[6];
                        for (int i = 0; i < 6; i++)
                            vals[i] = double.Parse(matches[i].Value, System.Globalization.CultureInfo.InvariantCulture);
                        return new Pose(vals[0], vals[1], vals[2], vals[3], vals[4], vals[5]);
                    }
                }
                catch { }
                return null;
            }

            public int EyeRunProcess(string programName, string poseText = "", int flag = 1, int timeoutMs = 15000)
            {
                var cts = new CancellationTokenSource(timeoutMs);
                var task = Task.Run(async () =>
                {
                    while (!cts.IsCancellationRequested)
                    {
                        try
                        {
                            // Kald XML-RPC med program-navn (string)
                            var resp = await XmlRpcCallAsync("eye_run_process",
                                ("string", programName),
                                ("string", poseText),
                                ("int", flag.ToString())
                            );
                            var num = ParseFirstIntFromXmlRpcResponse(resp);
                            if (num > 0) return num;
                        }
                        catch { }
                        await Task.Delay(200, cts.Token);
                    }
                    return 0;
                }, cts.Token);
                try { task.Wait(cts.Token); return task.Result; } catch { return 0; }
            }

            public Pose? EyeGetValidObject(int index, int workpieceType)
            {
                var t = Task.Run(async () =>
                {
                    try
                    {
                        var resp = await XmlRpcCallAsync("eye_get_valid_object",
                            ("int", index.ToString()),
                            ("int", workpieceType.ToString())
                        );
                        return ParsePoseFromXmlRpcResponse(resp);
                    }
                    catch { return null; }
                });
                t.Wait();
                return t.Result;
            }

            public int RgGrip(int toolIndex, double width, double force)
            {
                var t = Task.Run(async () =>
                {
                    try
                    {
                        var resp = await XmlRpcCallAsync("rg_grip",
                            ("int", toolIndex.ToString()),
                            ("double", width.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                            ("double", force.ToString(System.Globalization.CultureInfo.InvariantCulture))
                        );
                        return ParseFirstIntFromXmlRpcResponse(resp);
                    }
                    catch { return -1; }
                });
                t.Wait();
                return t.Result;
            }
        }

        // --- Main logic svarende til din rensede URP-flow ---
        static void Main(string[] args)
        {
            Console.WriteLine("Starter UR sorter - IP og waypoints er sat ud fra sorter.cs. (se filecite). :contentReference[oaicite:3]{index=3}");

            var onrobot = new OnrobotClient(Config.OnrobotXmlRpcUrl);
            using var ur = new UrScriptClient(Config.RobotIp, Config.RobotPort);

            // Start Thread_1 på robot (DO7/DI4 sync) - script hentet fra URP flow
            string thread1Script = @"
def thread_1():
  while True:
    set_standard_digital_out(7, True)
    while get_standard_digital_in(4) == False:
      sync()
    end
    set_standard_digital_out(7, False)
    while get_standard_digital_in(4) == True:
      sync()
    end
    sync()
  end
end
run thread_1()
";
            try
            {
                ur.SendScript(thread1Script);
                Console.WriteLine("Thread_1 startet på robot (DO7/DI4 sync).");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fejl ved start af Thread_1: " + ex.Message);
            }

            while (true)
            {
                try
                {
                    // MoveJ Waypoint_1 (fra sorter.cs)
                    var wp = Config.Waypoint1;
                    var wpScript = $"movej(p[{wp[0]:F12},{wp[1]:F12},{wp[2]:F12},{wp[3]:F12},{wp[4]:F12},{wp[5]:F12}], a=1.3962634015954636, v=1.0471975511965976)";
                    ur.SendScript(wpScript);

                    // RG Grip initial (kaldes via OnRobot hvis tilgængelig)
                    Console.WriteLine("Kalder rg_grip via OnRobot (init)...");
                    var rgInit = onrobot.RgGrip(0, 105.0, 40.0);
                    Console.WriteLine("rg_grip init return: " + rgInit);

                    // Eyes locate (program id 15 som i jeres URP)
                    Console.WriteLine("Kører eyes_locate...");
                    int locateResult = onrobot.EyeRunProcess("g3_outline_brick", poseText: "");
                    Console.WriteLine("eyes_locate result: " + locateResult);
                    if (locateResult <= 0) { Thread.Sleep(200); continue; }

                    // For hver workpiece type (BLÅ=1, RØD=2, GRØN=3, GUL=4) - samme rækkefølge som i sorter.cs
                    for (int workpieceType = 1; workpieceType <= 4; workpieceType++)
                    {
                        Console.WriteLine($"Checker workpiece type {workpieceType}...");
                        var pose = onrobot.EyeGetValidObject(0, workpieceType);
                        if (pose == null)
                        {
                            Console.WriteLine($"Ingen pose for type {workpieceType}.");
                            continue;
                        }
                        Console.WriteLine($"Fundet pose: {pose}");

                        // Approach & pick similar til URP flow (movel down, rg_grip, movel up, movel to assembly, release)
                        var approach = new Pose(pose.X, pose.Y, pose.Z + Config.PickApproachOffset, pose.Rx, pose.Ry, pose.Rz);
                        var pickPose = new Pose(pose.X, pose.Y, pose.Z, pose.Rx, pose.Ry, pose.Rz);

                        ur.SendScript($"movej({approach}, a=1.3962634015954636, v=1.0471975511965976)");
                        ur.SendScript($"movel({pickPose}, a=1.2, v=0.25)");

                        Console.WriteLine("Pickup: kalder rg_grip (pick)...");
                        var gripRes = onrobot.RgGrip(0, 0.0, 0.0);
                        // fallback if OnRobot grip not available:
                        // ur.SendScript("set_standard_digital_out(1, True)");
                        Thread.Sleep(200);

                        ur.SendScript($"movel({approach}, a=0.5, v=0.2)");

                        int indexForAssembly = workpieceType - 1;
                        double assemblyX = Config.AssemblyBaseX + Config.AssemblySpacing * indexForAssembly;
                        double assemblyY = Config.AssemblyBaseY;
                        double assemblyZ = pickPose.Z + 0.02;
                        var assemblyPose = new Pose(assemblyX, assemblyY, assemblyZ, pickPose.Rx, pickPose.Ry, pickPose.Rz);

                        ur.SendScript($"movel({assemblyPose}, a=0.5, v=0.2)");

                        // Release: bruger UR DOut
                        ur.SendScript("set_standard_digital_out(1, False)");
                        Thread.Sleep(100);

                        Console.WriteLine($"Placeret workpiece type {workpieceType} på assembly spot.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Fejl i hovedloop: " + ex.Message);
                }
                Thread.Sleep(200);
            }
        }
    }
}
