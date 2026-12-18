using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Repit.Infrastructure.Auth;

namespace Repit.Tests.Auth;

// Проверяет чтение идентификатора, роли и статуса из HttpContext.
public class CurrentUserServiceTests
{
    [Fact]
    public void Properties_ReadIdentityAndRoleFromHttpContext()
    {
        // Создаём HTTP-контекст для запроса от вошедшего администратора.
        var context = new DefaultHttpContext();
        // Добавляем claims пользователя и схему аутентификации.
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "42"),
            new Claim(ClaimTypes.Role, "Admin")
        ], "Bearer"));

        // Передаём контекст сервису, который читает claims текущего запроса.
        var service = new CurrentUserService(new HttpContextAccessor { HttpContext = context });

        // Свойства сервиса должны соответствовать заданным claims.
        Assert.Equal(42, service.UserId);
        Assert.Equal("Admin", service.Role);
        Assert.True(service.IsAuthenticated);
    }

    [Fact]
    public void Properties_ReturnSafeDefaultsWithoutAuthenticatedContext()
    {
        // Без активного HTTP-запроса accessor не содержит пользователя.
        var service = new CurrentUserService(new HttpContextAccessor());

        // Сервис возвращает безопасные значения гостя и сообщает об отсутствии входа.
        Assert.Equal(0, service.UserId);
        Assert.Equal("Guest", service.Role);
        Assert.False(service.IsAuthenticated);
    }
}
