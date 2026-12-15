using System.Reflection;

namespace {App}.Api.Tests.Architecture;

internal static class AppAssemblies
{
    public static readonly Assembly Core = Assembly.Load("{App}.Core");
    public static readonly Assembly Repository = Assembly.Load("{App}.Repository");
    public static readonly Assembly Base = Assembly.Load("{App}.Base");
    public static readonly Assembly Api = Assembly.Load("{App}.Api");

    public static readonly Assembly[] All = [Core, Repository, Base, Api];

    public static IEnumerable<Type> Types =>
        All.SelectMany(assembly => assembly.GetTypes()).Where(type => !type.Name.Contains('<', StringComparison.Ordinal));

    public static IEnumerable<Type> Concrete => Types.Where(type => type is { IsClass: true, IsAbstract: false });

    public static DirectoryInfo RepositoryRoot
    {
        get
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "{Solution}")))
            {
                directory = directory.Parent;
            }

            return directory ?? throw new InvalidOperationException("{Solution} not found above the test output.");
        }
    }
}
