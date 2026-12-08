namespace TBSCore.Domain.Configurations.Armies;

public sealed record UnitConfiguration(
    IReadOnlyList<int> ExpToNextLevel,
    UnitStatsWeights StatsWeights
);