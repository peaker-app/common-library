using Common.Contracts.Abstractions;

namespace Common.Contracts.Ascents;

public sealed record AscentUpdated : IntegrationEvent
{
    private const string DefaultModerationStatus = "Visible";

    public required Guid AscentId { get; init; }

    public required Guid UserId { get; init; }

    public required Guid PeakId { get; init; }

    public required DateOnly AscentDate { get; init; }

    public required string Visibility { get; init; }

    public string ModerationStatus { get; init; } = DefaultModerationStatus;

    public IReadOnlyList<Guid> CompanionIds { get; init; } = [];
}
