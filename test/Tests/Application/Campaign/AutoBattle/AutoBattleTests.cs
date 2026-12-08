using Ardalis.GuardClauses;

using FluentAssertions;

using NSubstitute;

using TBSCore.Application.Campaign.AutoBattle;
using TBSCore.Application.Repositories;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Armies.Combat;

namespace Tests.Application.Campaign.AutoBattle;

public sealed class AutoBattleTests
{
    [Fact]
    public async Task Handle_ShouldThrow_WhenArmyNotFoundInDb()
    {
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var calculator = new AutoBattleCalculator(
            TestData.UnitCatalog,
            TestData.AutoBattleConfiguration,
            new UnitStatsCalculator(TestData.UnitConfiguration)
        );
        var handler = new AutoBattleCommandHandler(unitOfWork, calculator);

        var action = () => handler.Handle(new AutoBattleCommand(default, default), default);

        await action.Should().ThrowAsync<NotFoundException>();
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }
}