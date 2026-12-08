using MediatR;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Configurations.Armies;
using TBSCore.Domain.Configurations.Cities;
using TBSCore.Domain.Configurations.Factions;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Campaign.Lifecycle;

public sealed class StartCampaignCommandHandler(
    IUnitOfWork unitOfWork,
    FactionCatalog factionCatalog,
    CityCatalog cityCatalog,
    BuildingCatalog buildingCatalog,
    UnitCatalog unitCatalog
) : IRequestHandler<StartCampaignCommand, CampaignId>
{
    public async Task<CampaignId> Handle(StartCampaignCommand request, CancellationToken ct)
    {
        var result = WorldInitializer.Initialize(
            CampaignId.New(),
            request.PlayersFactions,
            factionCatalog,
            cityCatalog,
            buildingCatalog,
            unitCatalog
        );

        unitOfWork.CampaignRepository.Add(result.Campaign);
        unitOfWork.FactionRepository.AddRange(result.Factions);
        unitOfWork.CityRepository.AddRange(result.Cities);
        unitOfWork.ArmyRepository.AddRange(result.Armies);
        unitOfWork.AiAgentRepository.AddRange(result.AiAgents);
        unitOfWork.DiplomacyRelationRepository.AddRange(result.DiplomacyRelations);

        await unitOfWork.SaveChangesAsync(ct);
        return result.Campaign.Id;
    }
}