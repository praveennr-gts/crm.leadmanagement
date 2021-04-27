using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;

namespace Gabriels.CRM.BusinessLayer.Sharing
{
	public class SharingMapperProfile : Profile
	{
		public SharingMapperProfile()
		{
			CreateMap<ShareOptionInfo, ShareOption>().ReverseMap();

			CreateMap<ShareUserInfo, ShareUser>().ReverseMap();

			CreateMap<SharingRuleInfo, SharingRule>().ReverseMap();
		}
	}
}

