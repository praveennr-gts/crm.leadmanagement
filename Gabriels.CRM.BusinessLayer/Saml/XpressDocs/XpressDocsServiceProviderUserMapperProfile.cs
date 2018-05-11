using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs;

namespace Gabriels.CRM.BusinessLayer.Saml.XpressDocs
{
	public class XpressDocsServiceProviderUserMapperProfile : Profile
	{
		public XpressDocsServiceProviderUserMapperProfile()
		{
			CreateMap<XpressDocsServiceProviderUserInfo, XpressDocsServiceProviderUser>()
					.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
					.ForMember(dst => dst.UserId, map => map.MapFrom(src => src.UserId))
					.ForMember(dst => dst.Email, map => map.MapFrom(src => src.Email))
					.ForMember(dst => dst.OfficeId, map => map.MapFrom(src => src.OfficeId))
					.ForMember(dst => dst.Role, map => map.MapFrom(src => src.Role))
					.ForMember(dst => dst.OfficeName, map => map.MapFrom(src => src.OfficeName))
					.ForMember(dst => dst.OfficeAddress1, map => map.MapFrom(src => src.OfficeAddress1))
					.ForMember(dst => dst.OfficeAddress2, map => map.MapFrom(src => src.OfficeAddress2))
					.ForMember(dst => dst.OfficeCity, map => map.MapFrom(src => src.OfficeCity))
					.ForMember(dst => dst.OfficeState, map => map.MapFrom(src => src.OfficeState))
					.ForMember(dst => dst.OfficeZip, map => map.MapFrom(src => src.OfficeZip))
					.ForMember(dst => dst.OfficePhone, map => map.MapFrom(src => src.OfficePhone))
					.ForMember(dst => dst.UserExists, map => map.MapFrom(src => src.UserExists));
		}
	}
}
