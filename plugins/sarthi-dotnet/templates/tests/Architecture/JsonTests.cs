namespace {App}.Api.Tests.Architecture;

public sealed class JsonTests
{
    private static readonly string[] Forbidden =
    [
        "JsonSerializer.",
        "JsonNode.Parse",
        "JsonObject.Parse",
        "JsonSerializerOptions.Web",
        "new JsonSerializerOptions",
        "JsonSerializerDefaults",
        "ToObjectFromJson",
        "FromObjectAsJson",
    ];

    private static readonly string[] Folders = ["apps", "libs"];

    [Fact]
    public void ProductionCode_ReadsAndWritesJson_OnlyThroughTheJsonService()
    {
        var root = AppAssemblies.RepositoryRoot.FullName;
        var offenders =
            from folder in Folders
            let path = Path.Combine(root, folder)
            where Directory.Exists(path)
            from file in Directory.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories)
            where !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            where !file.EndsWith($"{Path.DirectorySeparatorChar}JsonService.cs", StringComparison.Ordinal)
            let text = File.ReadAllText(file)
            from token in Forbidden
            where text.Contains(token, StringComparison.Ordinal)
            select $"{Path.GetRelativePath(root, file)} uses {token}";

        Assert.Empty(offenders);
    }
}
