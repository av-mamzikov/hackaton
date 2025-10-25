using QuestLog.Application.Services;

namespace QuestLog.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");

        group.MapGet("/me", async (HttpContext context, UserService userService) =>
        {
            var userId = (Guid)context.Items["UserId"]!;
            var profile = await userService.GetUserProfileAsync(userId);
            
            if (profile == null)
                return Results.NotFound();

            return Results.Ok(profile);
        })
        .WithName("GetUserProfile")
        .WithOpenApi();
    }
}
