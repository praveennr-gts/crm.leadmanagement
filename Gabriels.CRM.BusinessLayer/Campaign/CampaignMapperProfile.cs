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
					.ForMember(dst => dst.SerializedFilters, map => map.MapFrom((src, dest, result) => src.SerializedSearchParameters))
					.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();

		}
	}
}

