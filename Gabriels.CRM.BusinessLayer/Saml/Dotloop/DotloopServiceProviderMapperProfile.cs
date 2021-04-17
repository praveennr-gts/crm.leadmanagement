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
					.ForMember(dst => dst.IdServiceProvider, map => map.MapFrom((src, dest, result) => src.IdServiceProvider))
					.ForMember(dst => dst.IdWebsite, map => map.MapFrom((src, dest, result) => src.IdWebsite))
					.ForMember(dst => dst.Issuer, map => map.MapFrom((src, dest, result) => src.Issuer))
					.ForMember(dst => dst.AssertionExpirationMinutes, map => map.MapFrom((src, dest, result) => src.AssertionExpirationMinutes))
					.ForMember(dst => dst.Audience, map => map.MapFrom((src, dest, result) => src.Audience))
					.ForMember(dst => dst.Recipient, map => map.MapFrom((src, dest, result) => src.Recipient))
					.ForMember(dst => dst.Certificate, map => map.MapFrom((src, dest, result) => src.Certificate))				
					.ForMember(dst => dst.CertificatePassword, map => map.MapFrom((src, dest, result) => src.CertificatePassword));
		}
	}
}
