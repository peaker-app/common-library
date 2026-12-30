using Common.Contracts.Abstractions;

namespace Common.Contracts.Moderation;

public sealed record ContentRestored : IntegrationEvent
{
    public required string TargetType { get; init; }

    public required Guid TargetId { get; init; }

    public required Guid OwnerUserId { get; init; }

    public required Guid ActionId { get; init; }
}
