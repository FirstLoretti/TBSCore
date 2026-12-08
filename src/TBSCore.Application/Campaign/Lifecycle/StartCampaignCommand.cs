using MediatR;

using TBSCore.Domain;
using TBSCore.Domain.Entities.Campaigns;

namespace TBSCore.Application.Campaign.Lifecycle;

public sealed record StartCampaignCommand(IReadOnlyCollection<FactionType> PlayersFactions) : IRequest<CampaignId>;