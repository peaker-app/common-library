using Common.Contracts.Abstractions;

namespace Common.Contracts.Social;

public sealed record FollowAccepted : IntegrationEvent
{
    public required Guid FollowerId { get; init; }

    public required Guid FolloweeId { get; init; }
}
