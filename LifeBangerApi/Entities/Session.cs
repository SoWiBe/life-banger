namespace LifeBangerApi.Entities;

/// <summary>
/// Session for the tracking
/// </summary>
/// <param name="Id"></param>
/// <param name="TopicId"></param>
/// <param name="StartedAt"></param>
/// <param name="EndedAt"></param>
public sealed class Session(Guid Id, Guid TopicId, DateTime StartedAt, DateTime? EndedAt);