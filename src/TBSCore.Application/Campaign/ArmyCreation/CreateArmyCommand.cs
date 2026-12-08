using MediatR;

using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.ArmyCreation;

public sealed record CreateArmyCommand(CityId CityId, UnitType GeneralType) : IRequest<ArmyId>;