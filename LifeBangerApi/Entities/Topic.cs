namespace LifeBangerApi.Entities;

/// <summary>
/// Organization for tracking: any of your choice
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
public sealed record Topic(Guid Id, string Name);