using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;

namespace Gabriels.CRM.BusinessLayer.Campaigns
{
	public class CampaignMapperProfile : Profile
	{
		public CampaignMapperProfile()
		{
			CreateMap<ListingSearchCampaignInfo, ListingSearchCampaign>()
				.ForMember(dst => dst.SerializedFilters, map => map.MapFrom(src => src.SerializedSearchParameters))
				.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();
			CreateMap<QueueDripEmailPendingInfo, QueueDripEmailPending>().ReverseMap();
			CreateMap<CampaignReciepientGroupsInfo, CampaignReciepientGroups>().ReverseMap();
			CreateMap<MassEmailCampaignInfo, MassEmailCampaign>()
				.ForMember(dst => dst.Name, map => map.MapFrom(src => src.CampaignName))
				.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();
			CreateMap<DripMarketingCampaignInfo, DripMarketingCampaign>()
				.ForMember(dst => dst.Description, map => map.MapFrom(src => src.DripMarketingWorkflowDescription))
				.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();
			CreateMap<CampaignEmailImpressionInfo, CampaignEmailImpression>().ReverseMap();
			CreateMap<CampaignEmailInfo, CampaignEmail>().ReverseMap();
		}
	}
}

