using LifeBangerApi.Entities;

namespace LifeBangerApi.Features.Topics.GetTopics;

public record GetTopicsResponse(IReadOnlyList<TopicItemDto> Items, int Count);
public record TopicItemDto(Guid Id, string Name);