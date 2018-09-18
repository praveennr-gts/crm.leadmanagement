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
					.ForMember(dst => dst.IdWebsite, map => map.MapFrom(src => src.IdWebsite))
					.ForMember(dst => dst.Issuer, map => map.MapFrom(src => src.Issuer))
					.ForMember(dst => dst.AssertionExpirationMinutes, map => map.MapFrom(src => src.AssertionExpirationMinutes))
					.ForMember(dst => dst.Audience, map => map.MapFrom(src => src.Audience))
					.ForMember(dst => dst.Subject, map => map.MapFrom(src => src.Subject))
					.ForMember(dst => dst.Recipient, map => map.MapFrom(src => src.Recipient))
					.ForMember(dst => dst.Certificate, map => map.MapFrom(src => src.Certificate))				
					.ForMember(dst => dst.CertificatePassword, map => map.MapFrom(src => src.CertificatePassword));
		}
	}
}
