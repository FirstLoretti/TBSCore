using TBSCore.Domain.Entities.Armies;

namespace TBSCore.WebApi.Controllers.Armies;

public sealed record CreateArmyRequest(Guid CityId, UnitType GeneralType);

public sealed record MoveArmyRequest(float X, float Y);

public sealed record RecruitUnitRequest(UnitType UnitType, Guid CityId);