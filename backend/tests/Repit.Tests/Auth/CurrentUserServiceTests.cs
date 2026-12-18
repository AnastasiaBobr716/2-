using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Repit.Infrastructure.Auth;

namespace Repit.Tests.Auth;

public class CurrentUserServiceTests
{
    [Fact]
    public void Properties_ReadIdentityAndRoleFromHttpContext()
    {
        var context = new DefaultHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "42"),
            new Claim(ClaimTypes.Role, "Admin")
        ], "Bearer"));

        var service = new CurrentUserService(new HttpContextAccessor { HttpContext = context });

        Assert.Equal(42, service.UserId);
        Assert.Equal("Admin", service.Role);
        Assert.True(service.IsAuthenticated);
    }

    [Fact]
    public void Properties_ReturnSafeDefaultsWithoutAuthenticatedContext()
    {
        var service = new CurrentUserService(new HttpContextAccessor());

        Assert.Equal(0, service.UserId);
        Assert.Equal("Guest", service.Role);
        Assert.False(service.IsAuthenticated);
    }
}
