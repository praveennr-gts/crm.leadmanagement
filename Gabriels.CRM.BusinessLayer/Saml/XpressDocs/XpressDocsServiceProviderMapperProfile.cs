using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs;

namespace Gabriels.CRM.BusinessLayer.Saml.XpressDocs
{
	public class XpressDocsServiceProviderMapperProfile : Profile
	{
		public XpressDocsServiceProviderMapperProfile()
		{
			CreateMap<XpressDocsServiceProviderInfo, XpressDocsServiceProvider>()
					.ForMember(dst => dst.IdServiceProvider, map => map.MapFrom((src, dest, result) => src.IdServiceProvider))
					.ForMember(dst => dst.IssuerId, map => map.MapFrom((src, dest, result) => src.IssuerId))
					.ForMember(dst => dst.CompanyId, map => map.MapFrom((src, dest, result) => src.CompanyId))
					.ForMember(dst => dst.IdWebsite, map => map.MapFrom((src, dest, result) => src.IdWebsite))
					.ForMember(dst => dst.SSOHttpRedirectBinding, map => map.MapFrom((src, dest, result) => src.SSOHttpRedirectBinding));
		}
	}
}
