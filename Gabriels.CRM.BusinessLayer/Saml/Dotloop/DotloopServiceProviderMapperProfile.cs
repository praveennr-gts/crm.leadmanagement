using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.Dotloop;

namespace Gabriels.CRM.BusinessLayer.Saml.Dotloop
{
	public class DotloopServiceProviderMapperProfile : Profile
	{
		public DotloopServiceProviderMapperProfile()
		{
			CreateMap<DotloopServiceProviderInfo, DotloopServiceProvider>()
					.ForMember(dst => dst.IdServiceProvider, map => map.MapFrom(src => src.IdServiceProvider))
					.ForMember(dst => dst.IssuerId, map => map.MapFrom(src => src.IssuerId))
					.ForMember(dst => dst.CompanyId, map => map.MapFrom(src => src.CompanyId))
					.ForMember(dst => dst.IdWebsite, map => map.MapFrom(src => src.IdWebsite))
					.ForMember(dst => dst.SSOHttpRedirectBinding, map => map.MapFrom(src => src.SSOHttpRedirectBinding));
		}
	}
}
