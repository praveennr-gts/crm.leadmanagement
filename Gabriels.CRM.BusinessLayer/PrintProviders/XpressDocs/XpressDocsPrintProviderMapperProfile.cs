using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayer.Entities.PrintProviders.XpressDocs;

namespace Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs
{
	public class XpressDocsPrintProviderMapperProfile : Profile
	{
		public XpressDocsPrintProviderMapperProfile()
		{
			CreateMap<XpressDocsPrintProviderInfo, XpressDocsPrintProvider>()
					.ForMember(dst => dst.IdPrintProvider, map => map.MapFrom((src, dest, result) => src.IdPrintProvider))
					.ForMember(dst => dst.IdWebsite, map => map.MapFrom((src, dest, result) => src.IdWebsite))
					.ForMember(dst => dst.PrintApiEndpointUri, map => map.MapFrom((src, dest, result) => src.PrintApiEndpointUri));
		}
	}
}
