using System.Collections.Frozen;
using System.Collections.Immutable;

using TBSCore.Domain.Entities.Armies;

namespace TBSCore.Domain.Configurations.Armies;

public sealed class UnitCatalog(IReadOnlyCollection<UnitTemplate> templates)
{
    private readonly FrozenDictionary<UnitType, UnitTemplate> _units = templates.ToFrozenDictionary(t => t.Type);

    public ImmutableArray<UnitTemplate> AllTemplates => _units.Values;
    public UnitTemplate GetTemplate(UnitType unitType) => _units[unitType];
}