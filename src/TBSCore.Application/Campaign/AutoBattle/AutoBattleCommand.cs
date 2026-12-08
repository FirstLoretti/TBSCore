using MediatR;

using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Armies.Combat;

namespace TBSCore.Application.Campaign.AutoBattle;

public sealed record AutoBattleCommand(
    ArmyId AttackerId,
    ArmyId DefenderId
) : IRequest<BattleResult>;