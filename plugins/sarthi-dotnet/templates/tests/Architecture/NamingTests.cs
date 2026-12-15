using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace {App}.Api.Tests.Architecture;

public sealed partial class NamingTests
{
    private static readonly string[] ProductionFolders = ["apps", "libs"];

    private static readonly string[] BannedSuffixes = ["Dto", "Helper", "Helpers", "Manager", "Utils", "Util", "View", "Record", "Body"];

    [Fact]
    public void NoType_UsesABannedSuffix() =>
        Assert.All(
            AppAssemblies.Types,
            type => Assert.DoesNotContain(BannedSuffixes, suffix => type.Name.Split('`')[0].EndsWith(suffix, StringComparison.Ordinal))
        );

    [Fact]
    public void Interfaces_StartWithI() =>
        Assert.All(AppAssemblies.Types.Where(type => type.IsInterface), type => Assert.Matches("^I[A-Z]", type.Name));

    [Fact]
    public void Services_EndWithService_AndHaveTheirOwnInterface() =>
        Assert.All(
            AppAssemblies.Concrete.Where(type => type.Assembly == AppAssemblies.Base && Implements(type, "IServiceBase`1")),
            type =>
            {
                Assert.EndsWith("Service", type.Name, StringComparison.Ordinal);
                Assert.Contains(type.GetInterfaces(), contract => contract.Name == $"I{type.Name}");
            }
        );

    [Fact]
    public void Repositories_AreNamedAfterTheirModel_AndTheirEntityToo() =>
        Assert.All(
            AppAssemblies.Concrete.Where(type => BaseRepositoryArguments(type) is not null),
            type =>
            {
                var arguments = BaseRepositoryArguments(type)!;
                Assert.Equal($"{arguments[0].Name}Repository", type.Name);
                Assert.Equal($"{arguments[0].Name}Entity", arguments[1].Name);
                Assert.Contains(type.GetInterfaces(), contract => contract.Name == $"I{type.Name}");
            }
        );

    [Fact]
    public void Stores_EndWithStore() =>
        Assert.All(
            AppAssemblies.Concrete.Where(type => type.GetInterfaces().Any(contract => contract.Name.EndsWith("Store", StringComparison.Ordinal))),
            type => Assert.EndsWith("Store", type.Name, StringComparison.Ordinal)
        );

    [Fact]
    public void Validators_AreNamedAfterTheModelTheyValidate() =>
        Assert.All(
            AppAssemblies.Concrete.SelectMany(type => type.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition().Name == "IValidator`1")
                .Select(contract => (type, model: contract.GetGenericArguments()[0]))),
            pair => Assert.Equal($"{pair.model.Name}Validator", pair.type.Name)
        );

    [Fact]
    public void Controllers_AreVersionedAndEndWithController() =>
        Assert.All(
            AppAssemblies.Concrete.Where(type => typeof(ControllerBase).IsAssignableFrom(type)),
            type =>
            {
                Assert.EndsWith("Controller", type.Name, StringComparison.Ordinal);
                Assert.Matches(@"^{App}\.Api\.Controllers\.V\d+$", type.Namespace!);
            }
        );

    [Fact]
    public void ApiModels_LiveInTheApiModelsNamespaceOnly() =>
        Assert.All(
            AppAssemblies.Types.Where(type => type.Name.EndsWith("Model", StringComparison.Ordinal) && !type.IsInterface),
            type => Assert.Equal("{App}.Api.Models", type.Namespace)
        );

    [Fact]
    public void EachSourceFile_DeclaresOneTypeNamedAfterIt()
    {
        var root = AppAssemblies.RepositoryRoot.FullName;
        var mismatches = ProductionFolders
            .Select(folder => Path.Combine(root, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Select(file => (file, names: TopLevelType().Matches(File.ReadAllText(file)).Select(match => match.Groups[1].Value).ToHashSet()))
            .Where(entry => entry.names.Count > 0 && !entry.names.SetEquals([Path.GetFileNameWithoutExtension(entry.file)]))
            .Select(entry => $"{Path.GetRelativePath(root, entry.file)}: {string.Join(", ", entry.names)}");

        Assert.Empty(mismatches);
    }

    private static bool Implements(Type type, string openInterfaceName) =>
        type.GetInterfaces().Any(contract => contract.IsGenericType && contract.GetGenericTypeDefinition().Name == openInterfaceName);

    private static Type[]? BaseRepositoryArguments(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition().Name == "BaseRepository`2")
            {
                return current.GetGenericArguments();
            }
        }

        return null;
    }

    [GeneratedRegex(@"^(?:\[[^\]]*\]\s*)*(?:(?:public|internal|file|sealed|static|abstract|partial|readonly)\s+)*(?:class|record(?:\s+struct)?|interface|enum|struct)\s+(\w+)", RegexOptions.Multiline)]
    private static partial Regex TopLevelType();
}
