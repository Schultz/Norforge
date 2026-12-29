using System.Text.Json;
using System.Text.Json.Nodes;

namespace PlayMcp;

/// <summary>A mistake of the caller's: told as it is.</summary>
internal sealed class Refusal(string message) : Exception(message);

/// <param name="Kind">string, integer, boolean.</param>
internal sealed record Argument(string Name, string Kind, string Help, bool Needed = false, string[]? OneOf = null);
internal sealed record Tool(string Name, string Help, bool OnlyLooks, Argument[] Arguments, Func<JsonObject, JsonArray> Run);

/// <summary>MCP over standard input and output: a JSON-RPC message a line. Tools only.</summary>
internal static class Protocol
{
    private static readonly string[] s_versions = ["2025-11-25", "2025-06-18", "2025-03-26", "2024-11-05"];

    /// <returns>Null: nothing is to be said.</returns>
    public static JsonObject? Answer(string line, Tools tools)
    {
        JsonNode? id = null;
        try
        {
            if (JsonNode.Parse(line) is not JsonObject asked)
                return Error(null, -32600, "A message is one JSON object");
            id = asked["id"]?.DeepClone();
            if (id == null)
                return null;   // a notification
            var with = asked["params"] as JsonObject ?? [];
            JsonObject? result = (string?)asked["method"] switch
            {
                "initialize" => new()
                {
                    ["protocolVersion"] = s_versions.Contains((string?)with["protocolVersion"]) ? (string?)with["protocolVersion"] : s_versions[0],
                    ["capabilities"] = new JsonObject { ["tools"] = new JsonObject() },
                    ["serverInfo"] = new JsonObject { ["name"] = "norforge-play", ["version"] = typeof(Protocol).Assembly.GetName().Version!.ToString(3) },
                    ["instructions"] = Tools.Instructions,
                },
                "ping" => [],
                "tools/list" => new() { ["tools"] = new JsonArray([.. tools.All.Select(Describe)]) },
                "tools/call" => Call(tools, with),
                _ => null,
            };
            return result == null ? Error(id, -32601, $"There is no {asked["method"]}") : new() { ["jsonrpc"] = "2.0", ["id"] = id, ["result"] = result };
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            return Error(id, id == null ? -32700 : -32602, e.Message);
        }
    }

    private static JsonObject Call(Tools tools, JsonObject with)
    {
        try
        {
            string? name = (string?)with["name"];
            Tool tool = tools.All.FirstOrDefault(t => t.Name == name) ?? throw new Refusal($"There is no tool {name}");
            var given = with["arguments"] as JsonObject ?? [];
            foreach (var (key, value) in given)
            {
                Argument argument = tool.Arguments.FirstOrDefault(a => a.Name == key) ?? throw new Refusal($"{name} has no {key}: it has {string.Join(", ", tool.Arguments.Select(a => a.Name))}");
                bool fits = argument.Kind switch
                {
                    "integer" => value is JsonValue v && v.TryGetValue(out int _),
                    "boolean" => value?.GetValueKind() is JsonValueKind.True or JsonValueKind.False,
                    _ => value?.GetValueKind() == JsonValueKind.String,
                };
                if (!fits)
                    throw new Refusal($"{key} is not of the kind {argument.Kind}");
                if (argument.OneOf != null && !argument.OneOf.Contains((string?)value))
                    throw new Refusal($"{key} is one of {string.Join(", ", argument.OneOf)}");
            }
            if (tool.Arguments.FirstOrDefault(a => a.Needed && given[a.Name] == null) is { } missing)
                throw new Refusal($"{name} needs {missing.Name}: {missing.Help}");
            return new() { ["content"] = tool.Run(given), ["isError"] = false };
        }
        catch (Exception e)
        {
            if (e is not Refusal)
                Console.Error.WriteLine(e);
            // A fault of the game's is worth its place: that is what one plays for
            return new() { ["content"] = Text(e is Refusal ? e.Message : $"The game failed: {e}"), ["isError"] = true };
        }
    }

    private static JsonNode Describe(Tool tool)
    {
        var properties = new JsonObject();
        foreach (Argument a in tool.Arguments)
        {
            var one = new JsonObject { ["type"] = a.Kind, ["description"] = a.Help };
            if (a.OneOf != null)
                one["enum"] = new JsonArray([.. a.OneOf.Select(x => (JsonNode)x)]);
            properties[a.Name] = one;
        }
        return new JsonObject
        {
            ["name"] = tool.Name, ["description"] = tool.Help,
            ["inputSchema"] = new JsonObject
            {
                ["type"] = "object", ["properties"] = properties, ["additionalProperties"] = false,
                ["required"] = new JsonArray([.. tool.Arguments.Where(a => a.Needed).Select(a => (JsonNode)a.Name)]),
            },
            ["annotations"] = new JsonObject { ["readOnlyHint"] = tool.OnlyLooks, ["destructiveHint"] = false, ["openWorldHint"] = false },
        };
    }

    public static JsonArray Text(string text) => [new JsonObject { ["type"] = "text", ["text"] = text }];
    public static JsonObject Picture(byte[] png) => new() { ["type"] = "image", ["data"] = Convert.ToBase64String(png), ["mimeType"] = "image/png" };

    private static JsonObject Error(JsonNode? id, int code, string message) =>
        new() { ["jsonrpc"] = "2.0", ["id"] = id, ["error"] = new JsonObject { ["code"] = code, ["message"] = message } };
}
