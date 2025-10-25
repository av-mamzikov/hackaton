using QuestLog.Application.Services;

namespace QuestLog.Api.Middleware;

public class DeviceAuthMiddleware
{
    private readonly RequestDelegate _next;

    public DeviceAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserService userService)
    {
        var deviceId = context.Request.Headers["x-device-id"].FirstOrDefault();

        if (string.IsNullOrEmpty(deviceId))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Missing x-device-id header" });
            return;
        }

        // Get or create user
        var user = await userService.GetOrCreateUserByDeviceIdAsync(deviceId);
        context.Items["UserId"] = user.Id;

        await _next(context);
    }
}

public static class DeviceAuthMiddlewareExtensions
{
    public static IApplicationBuilder UseDeviceAuth(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<DeviceAuthMiddleware>();
    }
}
