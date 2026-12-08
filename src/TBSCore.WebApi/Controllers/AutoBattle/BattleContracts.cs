namespace TBSCore.WebApi.Controllers.AutoBattle;

public sealed record StartAutoBattleRequest(Guid AttackerId, Guid DefenderId);