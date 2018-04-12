using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.DataAccessLayer.Entities.Saml;
using System.Security.Cryptography.X509Certificates;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	public class IdentityProviderMapperProfile: Profile
	{
		public IdentityProviderMapperProfile()
		{
			CreateMap<IdentityProviderInfo, IdentityProvider>()
					.ForMember(dst => dst.IssuerId, map => map.MapFrom(src => src.IssuerId))
					.ForMember(dst => dst.ServiceProviderEntityId, map => map.MapFrom(src => src.ServiceProviderEntityId))
					.ForMember(dst => dst.Certificate, map => map.MapFrom(src => new X509Certificate2(src.Certificate)))
					.ForMember(dst => dst.NameIdFormat, map => map.MapFrom(src => src.NameIdFormat))
					.ForMember(dst => dst.SSOHttpPostRedirectBinding, map => map.MapFrom(src => src.SSOHttpPostRedirectBinding))
					.ForMember(dst => dst.SSOHttpRedirectBinding, map => map.MapFrom(src => src.SSOHttpRedirectBinding));
		}
	}
}
