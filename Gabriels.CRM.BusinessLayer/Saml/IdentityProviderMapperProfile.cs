using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.DataAccessLayer.Entities.Saml;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	public class IdentityProviderMapperProfile: Profile
	{
		public IdentityProviderMapperProfile()
		{
			CreateMap<IdentityProviderInfo, IdentityProvider>()
					.ForMember(dst => dst.IdIdentityProvider, map => map.MapFrom((src, dest, result) => src.IdIdentityProvider))
					.ForMember(dst => dst.IdWebsite, map => map.MapFrom((src, dest, result) => src.IdWebsite))
					.ForMember(dst => dst.IssuerId, map => map.MapFrom((src, dest, result) => src.IssuerId))
					.ForMember(dst => dst.ServiceProviderEntityId, map => map.MapFrom((src, dest, result) => src.ServiceProviderEntityId))
					.ForMember(dst => dst.Certificate, map => map.MapFrom((src, dest, result) => string.IsNullOrEmpty(src.Certificate) ? null : new X509Certificate2(Encoding.UTF8.GetBytes(src.Certificate))))
					.ForMember(dst => dst.NameIdFormat, map => map.MapFrom((src, dest, result) => src.NameIdFormat))
					.ForMember(dst => dst.AllowUnsignedSamlResponse, map => map.MapFrom((src, dest, result) => src.AllowUnsignedSamlResponse))
					.ForMember(dst => dst.SSOHttpRedirectBinding, map => map.MapFrom((src, dest, result) => src.SSOHttpRedirectBinding));
		}
	}
}
