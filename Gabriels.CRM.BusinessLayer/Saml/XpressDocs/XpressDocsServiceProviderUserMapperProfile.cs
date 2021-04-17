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
					.ForMember(dst => dst.IdAppUser, map => map.MapFrom((src, dest, result) => src.IdAppUser))
					.ForMember(dst => dst.UserId, map => map.MapFrom((src, dest, result) => src.UserId))
					.ForMember(dst => dst.Email, map => map.MapFrom((src, dest, result) => src.Email))
					.ForMember(dst => dst.OfficeId, map => map.MapFrom((src, dest, result) => src.OfficeId))
					.ForMember(dst => dst.Role, map => map.MapFrom((src, dest, result) => src.Role))
					.ForMember(dst => dst.OfficeName, map => map.MapFrom((src, dest, result) => src.OfficeName))
					.ForMember(dst => dst.OfficeAddress1, map => map.MapFrom((src, dest, result) => src.OfficeAddress1))
					.ForMember(dst => dst.OfficeAddress2, map => map.MapFrom((src, dest, result) => src.OfficeAddress2))
					.ForMember(dst => dst.OfficeCity, map => map.MapFrom((src, dest, result) => src.OfficeCity))
					.ForMember(dst => dst.OfficeState, map => map.MapFrom((src, dest, result) => src.OfficeState))
					.ForMember(dst => dst.OfficeZip, map => map.MapFrom((src, dest, result) => src.OfficeZip))
					.ForMember(dst => dst.OfficePhone, map => map.MapFrom((src, dest, result) => src.OfficePhone))
					.ForMember(dst => dst.UserExists, map => map.MapFrom((src, dest, result) => src.UserExists));
		}
	}
}
