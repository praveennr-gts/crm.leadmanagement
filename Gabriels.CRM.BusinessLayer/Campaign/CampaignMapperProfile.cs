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
			CreateMap<QueueDripEmailPendingInfo, QueueDripEmailPending>()
				.ForMember(dst => dst.Subject, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Subject) ? src.Subject.Trim() : string.Empty))
				.ForMember(dst => dst.Body, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Body) ? src.Body.Trim() : string.Empty));				
			CreateMap<CampaignReciepientGroupsInfo, CampaignReciepientGroups>().ReverseMap();
			CreateMap<MassEmailCampaignInfo, MassEmailCampaign>()
				.ForMember(dst => dst.Name, map => map.MapFrom(src => src.CampaignName))
				.ForMember(dst => dst.PublicAccessToken, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PublicAccessToken) ? src.PublicAccessToken.Trim() : string.Empty))
				.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();
			CreateMap<DripMarketingCampaignInfo, DripMarketingCampaign>()
				.ForMember(dst => dst.Description, map => map.MapFrom(src => src.DripMarketingWorkflowDescription))
				.ForMember(dst => dst.IdListing, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.IdListing) ? src.IdListing.Trim() : null))
				.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();
			CreateMap<CampaignEmailImpressionInfo, CampaignEmailImpression>();
			CreateMap<CampaignEmailInfo, CampaignEmail>();
		}
	}
}

