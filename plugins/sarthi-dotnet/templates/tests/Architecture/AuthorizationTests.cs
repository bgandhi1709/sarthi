using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace {App}.Api.Tests.Architecture;

public sealed class AuthorizationTests
{
    private static IEnumerable<Type> Controllers =>
        AppAssemblies.Api.GetTypes().Where(type => type is { IsClass: true, IsAbstract: false } && typeof(ControllerBase).IsAssignableFrom(type));

    [Fact]
    public void EveryController_DeclaresItsOwnAuthorizeOrAllowAnonymous() =>
        Assert.Empty(Controllers
            .Where(type => !type.IsDefined(typeof(AuthorizeAttribute), inherit: false) && !type.IsDefined(typeof(AllowAnonymousAttribute), inherit: false))
            .Select(type => type.Name));

    [Fact]
    public void NoController_IsAnonymous() =>
        Assert.Empty(Controllers
            .Where(type => type.IsDefined(typeof(AllowAnonymousAttribute), inherit: true))
            .Select(type => type.Name));
}
