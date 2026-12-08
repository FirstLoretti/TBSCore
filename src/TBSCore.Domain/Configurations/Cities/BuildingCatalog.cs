using System.Collections.Frozen;
using System.Collections.Immutable;

using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Domain.Configurations.Cities;

public sealed class BuildingCatalog(IReadOnlyCollection<BuildingTemplate> templates)
{
    private readonly FrozenDictionary<BuildingType, BuildingTemplate> _buildings = templates.ToFrozenDictionary(t => t.Type);

    public ImmutableArray<BuildingTemplate> AllTemplates => _buildings.Values;
    public BuildingTemplate GetTemplate(BuildingType buildingType) => _buildings[buildingType];
}