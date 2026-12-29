using System.Text;
using Norforge;
using Norforge.SuperMetroid;
using PlayMcp;

// The game played by a program that speaks MCP: buttons in, pictures and words out. The game waits between two calls. It has no
// window and no sound output, and a save memory of its own: the player's files are only read.
//   PlayMcp [supermetroid_assets.dat] [--write folder]
//   PlayMcp [supermetroid_assets.dat] --check      tries the tools by the protocol; exit code 0: all right
string assets = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Norforge", GameAssets.FileName);
string write = Path.Combine(Path.GetTempPath(), "norforge-play");
bool check = false;
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--write" && i + 1 < args.Length)
        write = args[++i];
    else if (args[i] == "--check")
        check = true;
    else
        assets = args[i];
}
if (GameAssets.Problem(assets) is { } problem)
{
    Console.Error.WriteLine($"{assets}: {problem}. Start Norforge once with your ROM, it makes this file.");
    return 1;
}

if (check)
    return Check.Run(new Tools(new Session(GameAssets.Load(assets), Path.Combine(Path.GetTempPath(), $"norforge-play-check-{Environment.ProcessId}"))));

// Only the protocol goes to the output: what anything else writes there would break it
using var to = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
using var from = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false));
Console.SetOut(Console.Error);
var tools = new Tools(new Session(GameAssets.Load(assets), Path.GetFullPath(write)));
while (from.ReadLine() is { } line)
    if (line.Length > 0 && Protocol.Answer(line, tools) is { } answer)
        to.WriteLine(answer.ToJsonString());
return 0;
