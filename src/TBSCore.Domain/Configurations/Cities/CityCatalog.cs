using System.Collections.Frozen;
using System.Collections.Immutable;

using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Domain.Configurations.Cities;

public sealed class CityCatalog(IReadOnlyCollection<CityTemplate> templates)
{
    private readonly FrozenDictionary<CityType, CityTemplate> _cities = templates.ToFrozenDictionary(t => t.Type);

    public ImmutableArray<CityTemplate> AllTemplates => _cities.Values;
    public CityTemplate GetTemplate(CityType cityType) => _cities[cityType];
}