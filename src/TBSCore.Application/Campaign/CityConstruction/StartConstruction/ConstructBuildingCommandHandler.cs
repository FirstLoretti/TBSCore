using Ardalis.GuardClauses;

using MediatR;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Common;
using TBSCore.Domain.Configurations.Cities;
using TBSCore.Domain.Entities.Cities;

namespace TBSCore.Application.Campaign.CityConstruction.StartConstruction;

public sealed class ConstructBuildingCommandHandler(
    IUnitOfWork unitOfWork,
    BuildingCatalog catalog
) : IRequestHandler<ConstructBuildingCommand, Result<BuildingId>>
{
    public async Task<Result<BuildingId>> Handle(ConstructBuildingCommand request, CancellationToken ct)
    {
        var city = await unitOfWork.CityRepository.GetAsync(request.CityId, ct);
        Guard.Against.NotFound(request.CityId, city);

        var faction = await unitOfWork.FactionRepository.GetAsync(city.CampaignId, city.Faction, ct);
        Guard.Against.NotFound(city.Faction, faction);

        var template = catalog.GetTemplate(request.BuildingType);

        var cityResult = city.StartConstruction(template);
        if (cityResult.IsFailure) return cityResult;

        var factionResult = faction.SpendGold(template.Cost);
        if (factionResult.IsFailure) return factionResult.Error;

        await unitOfWork.SaveChangesAsync(ct);

        return cityResult;
    }
}