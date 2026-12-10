using LifeBangerApi.Database;
using Microsoft.EntityFrameworkCore;

namespace LifeBangerApi.Features.Topics.GetTopics;

public sealed class GetTopicsHandler(AppDbContext dbContext)
{
    public async Task<GetTopicsResponse> HandleAsync(GetTopicsQuery query, CancellationToken cancellationToken)
    {
        var totalCount = await dbContext.Topics.CountAsync(cancellationToken);
        var topics = dbContext.Topics;
        var items = await topics
            .OrderBy(x => x.Name)
            .Select(x => new TopicItemDto(x.Id, x.Name))
            .ToListAsync(cancellationToken);

        return new GetTopicsResponse(items, totalCount);
    }

}