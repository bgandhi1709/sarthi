namespace {App}.Api.Tests.Architecture;

public sealed class TenantFilterTests
{
    private static readonly string[] OutsideAnyTenant = [];

    [Fact]
    public void EveryQueryOnTenantData_GoesThroughTheTenantFilter()
    {
        var repository = new DirectoryInfo(Path.Combine(AppAssemblies.RepositoryRoot.FullName, "libs", "{App}.Repository"));
        var unfiltered = repository
            .EnumerateFiles("*.cs", SearchOption.AllDirectories)
            .Where(file => !file.FullName.Contains($"{Path.DirectorySeparatorChar}UnitOfWork{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(file => !file.FullName.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(file => !OutsideAnyTenant.Contains(file.Name))
            .SelectMany(file => File.ReadLines(file.FullName).Select(line => (file.Name, Line: line.Trim())))
            .Where(entry => entry.Line.Contains("EmptyQueryable", StringComparison.Ordinal) && !entry.Line.Contains("Implicit(", StringComparison.Ordinal))
            .Select(entry => $"{entry.Name}: {entry.Line}");

        Assert.Empty(unfiltered);
    }
}
