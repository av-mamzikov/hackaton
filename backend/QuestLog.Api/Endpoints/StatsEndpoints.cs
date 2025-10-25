using QuestLog.Application.Services;

namespace QuestLog.Api.Endpoints;

public static class StatsEndpoints
{
    public static void MapStatsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stats");

        group.MapGet("/summary", async (HttpContext context, StatsService statsService, DateTime? from = null, DateTime? to = null) =>
        {
            var userId = (Guid)context.Items["UserId"]!;
            var stats = await statsService.GetStatsSummaryAsync(userId, from, to);
            return Results.Ok(stats);
        })
        .WithName("GetStatsSummary")
        .WithOpenApi();
    }
}
