using System.Text.Json.Nodes;

namespace PlayMcp;

/// <summary>The tools as a program would call them: from power on into Ceres, back, and the same again.</summary>
internal static class Check
{
    public static int Run(Tools tools)
    {
        int wrong = 0;
        void That(string what, bool right)
        {
            Console.WriteLine($"{(right ? "ok   " : "WRONG")} {what}");
            wrong += right ? 0 : 1;
        }
        JsonObject Ask(string method, JsonObject with) =>
            Protocol.Answer(new JsonObject { ["jsonrpc"] = "2.0", ["id"] = 1, ["method"] = method, ["params"] = with }.ToJsonString(), tools)!;
        (bool Failed, string Text, string Picture) Call(string name, JsonObject? with = null)
        {
            JsonObject result = Ask("tools/call", new() { ["name"] = name, ["arguments"] = with ?? [] })["result"]!.AsObject();
            JsonArray content = result["content"]!.AsArray();
            return ((bool)result["isError"]!, string.Concat(content.Select(c => (string?)c!["text"])), string.Concat(content.Select(c => (string?)c!["data"])));
        }
        string Memory() => string.Concat(Enumerable.Range(0, 0x80).Select(i => Call("memory", new() { ["address"] = (i * 1024).ToString("X"), ["count"] = 1024 }).Text));

        That("says its version of the protocol", (string?)Ask("initialize", new() { ["protocolVersion"] = "2025-06-18" })["result"]!["protocolVersion"] == "2025-06-18");
        That("lists its tools", Ask("tools/list", [])["result"]!["tools"]!.AsArray().Count == tools.All.Length);
        That("no answer to a notification", Protocol.Answer("""{"jsonrpc":"2.0","method":"notifications/initialized"}""", tools) == null);
        That("a line that is no JSON is told", Protocol.Answer("{", tools)!["error"] != null);
        That("a method that is not there is told", Ask("prompts/list", [])["error"] != null);
        That("refuses a button that is not there", Call("press", new() { ["buttons"] = "z*5" }).Failed);
        That("refuses an argument that is not there", Call("press", new() { ["buttons"] = "a*5", ["speed"] = 2 }).Failed);
        That("refuses to write a run elsewhere", Call("save_run", new() { ["name"] = "../x" }).Failed);

        const string toCeres = "none*400, start*8, none*200, start*8, none*200, start*8, none*200, start*8, none*200, start*8, none*300, start*8, none*300";
        Call("start");
        var first = Call("press", new() { ["buttons"] = toCeres });
        That("plays, and shows it", !first.Failed && first.Picture.Length > 1000);
        string memory = Memory();
        That("a run is written", !Call("save_run", new() { ["name"] = "check" }).Failed);
        Call("keep", new() { ["name"] = "here" });
        string before = Call("press", new() { ["buttons"] = "right*60, a*30" }).Picture;
        string seen = Call("look").Picture, then = Memory();
        That("the wide picture leaves the game as it is", Call("look", new() { ["view"] = "wide", ["hd"] = true }).Picture.Length > 1000 && Call("look").Picture == seen && Memory() == then);
        Call("go_back", new() { ["name"] = "here" });
        That("goes back to a moment", Memory() == memory);
        That("and on from it the same", Call("press", new() { ["buttons"] = "right*60, a*30" }).Picture == before);
        Call("start");
        That("a run leads to the same", !Call("play_run", new() { ["name"] = "check" }).Failed && Memory() == memory);
        // As the game reports it: the picture changed on the way
        Directory.CreateDirectory(tools.Folder);
        string report = Path.Combine(tools.Folder, "report.zip");
        void Pack(string end)
        {
            using var zip = System.IO.Compression.ZipFile.Open(report, System.IO.Compression.ZipArchiveMode.Create);
            using var to = new StreamWriter(zip.CreateEntry("fault.run").Open());
            to.Write($"width 398\n000 50\nwidth 512\n000 60\n008 5\nwidth 256\n000 30\n{end}");
        }
        Pack("end 0123");
        That("a report is played, and told when it ends otherwise", Call("play_run", new() { ["report"] = report }).Text.Contains("did not end"));
        string sum = tools.Sum;
        File.Delete(report);
        Pack($"end {sum}");
        That("and when it ends the same", Call("play_run", new() { ["report"] = report }).Text.Contains("ended as when"));
        File.WriteAllText(Path.Combine(tools.Folder, "bad.run"), "zzz\n");
        That("a file that is no run is refused", Call("play_run", new() { ["name"] = "bad" }).Failed && Call("play_run").Failed);

        Call("start");
        Call("press", new() { ["buttons"] = "none*20", ["pictures"] = 0 });
        Call("go_back", new() { ["name"] = "here" });
        That("back to a moment of before the power was off, with its buttons", Memory() == memory && Call("save_run", new() { ["name"] = "again" }).Failed == false
            && File.ReadAllText(Path.Combine(tools.Folder, "again.run")) == File.ReadAllText(Path.Combine(tools.Folder, "check.run")));
        That("has sound to tell of", Call("sound").Text.Contains("Loudness"));

        string folder = tools.Folder;
        if (Directory.Exists(folder))
            Directory.Delete(folder, true);
        Console.WriteLine(wrong == 0 ? "OK" : $"{wrong} WRONG");
        return wrong == 0 ? 0 : 1;
    }
}
