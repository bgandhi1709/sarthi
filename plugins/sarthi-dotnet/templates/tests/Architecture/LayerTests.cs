using System.Reflection;

namespace {App}.Api.Tests.Architecture;

public sealed class LayerTests
{
    public static TheoryData<string, string[]> AllowedReferences =>
        new()
        {
            { "{App}.Core", [] },
            { "{App}.Repository", ["{App}.Core"] },
            { "{App}.Base", ["{App}.Core", "{App}.Repository"] },
            { "{App}.Api", ["{App}.Core", "{App}.Base"] },
        };

    [Theory]
    [MemberData(nameof(AllowedReferences))]
    public void EachLayer_ReferencesOnlyTheLayersBelowIt(string assembly, string[] allowed)
    {
        var references = AppAssemblies.All
            .Single(candidate => candidate.GetName().Name == assembly)
            .GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("{App}.", StringComparison.Ordinal));

        Assert.Empty(references.Except(allowed));
    }

    [Fact]
    public void Entities_AreInternalToTheRepository()
    {
        var entities = AppAssemblies.Repository.GetTypes()
            .Where(type => type.Namespace == "{App}.Repository.Entities" && !type.Name.Contains('<', StringComparison.Ordinal));

        Assert.All(entities, entity => Assert.False(entity.IsPublic, $"{entity.Name} is public"));
    }

    [Theory]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.Data.SqlClient")]
    public void SqlClientTypes_StayInTheRepositoryLayer(string sqlAssembly)
    {
        var referencing = AppAssemblies.All
            .Where(assembly => assembly != AppAssemblies.Repository)
            .Where(assembly => assembly.GetReferencedAssemblies().Any(reference => reference.Name == sqlAssembly))
            .Select(assembly => assembly.GetName().Name);

        Assert.Empty(referencing);
    }

    public static TheoryData<string, string> ClientOwners =>
        new()
        {
            { "{App}.Repository.{App}Context", "UnitOfWork`1" },
            { "Azure.Storage.Blobs.BlobContainerClient", "*Store" },
            { "Azure.Storage.Blobs.BlobServiceClient", "*Store" },
        };

    [Theory]
    [MemberData(nameof(ClientOwners))]
    public void AClient_IsHeldOnlyByItsOwner(string clientName, string owner)
    {
        var client = AppAssemblies.All.Select(assembly => assembly.GetType(clientName)).FirstOrDefault(type => type is not null)
            ?? AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetType(clientName)).FirstOrDefault(type => type is not null);
        if (client is null)
        {
            return;
        }

        var holders = AppAssemblies.Concrete
            .Where(type => type != client && Holds(type, client))
            .Select(type => type.Name)
            .Distinct();

        Assert.All(holders, holder => Assert.True(owner.StartsWith('*') ? holder.EndsWith(owner[1..], StringComparison.Ordinal) : holder == owner, $"{holder} holds {client.Name}; only {owner} may."));
    }

    [Fact]
    public void Options_HaveASectionName_AndNoDefaults()
    {
        var options = AppAssemblies.Concrete.Where(type => type.Name.EndsWith("Options", StringComparison.Ordinal));

        Assert.All(options, type =>
        {
            Assert.EndsWith(".Configuration", type.Namespace, StringComparison.Ordinal);
            Assert.NotNull(type.GetField("SectionName", BindingFlags.Public | BindingFlags.Static));

            var instance = Activator.CreateInstance(type)!;
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var value = property.GetValue(instance);
                var empty = value is null
                    || value is string { Length: 0 }
                    || (property.PropertyType.IsValueType && value.Equals(Activator.CreateInstance(property.PropertyType)));
                Assert.True(empty, $"{type.Name}.{property.Name} has a default; set it in the environment's parameter file instead.");
            }
        });
    }

    private static bool Holds(Type type, Type client) =>
        type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Any(field => Mentions(field.FieldType, client))
        || type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            .SelectMany(constructor => constructor.GetParameters())
            .Any(parameter => Mentions(parameter.ParameterType, client));

    private static bool Mentions(Type candidate, Type client) =>
        client.IsAssignableFrom(candidate) || (candidate.IsGenericType && candidate.GetGenericArguments().Any(argument => Mentions(argument, client)));
}
