using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayer.Entities.Users;

namespace Gabriels.CRM.BusinessLayer.Users
{
	public class UserMapper : Profile
	{
		public UserMapper()
		{
			CreateMap<SsoCredentialsInfo, SsoCredentials>()
				.ForMember(dst => dst.Login, map => map.MapFrom(src => src.Login ?? string.Empty))
				.ForMember(dst => dst.UserID, map => map.MapFrom(src => src.UserID ?? string.Empty))
				.ForMember(dst => dst.UId, map => map.MapFrom(src => src.AgentLinkID ?? string.Empty))
				.ForMember(dst => dst.FirstName, map => map.MapFrom(src => src.FirstName ?? string.Empty))
				.ForMember(dst => dst.LastName, map => map.MapFrom(src => src.LastName ?? string.Empty))
				.ForMember(dst => dst.EmailAddress, map => map.MapFrom(src => src.EmailAddress ?? string.Empty))
				.ForMember(dst => dst.OfficeName, map => map.MapFrom(src => src.OfficeName ?? string.Empty))
				.ForMember(dst => dst.CompanyID, map => map.MapFrom(src => src.CompanyID ?? string.Empty))
				.ForMember(dst => dst.OfficeID, map => map.MapFrom(src => src.OfficeLinkId ?? string.Empty))
				.ForMember(dst => dst.OfficeAddress1, map => map.MapFrom(src => src.OfficeAddress1 ?? string.Empty))
				.ForMember(dst => dst.OfficeCity, map => map.MapFrom(src => src.OfficeCity ?? string.Empty))
				.ForMember(dst => dst.OfficeState, map => map.MapFrom(src => src.OfficeState ?? string.Empty))
				.ForMember(dst => dst.OfficeZip, map => map.MapFrom(src => src.OfficeZip ?? string.Empty))
				.ForMember(dst => dst.OfficeCountry, map => map.MapFrom(src => src.OfficeCountry ?? "US"))
				.ForMember(dst => dst.OfficePhone, map => map.MapFrom(
					(src, dest, result) =>
					{
						var officePhone = src.OfficePhone;
						if(!string.IsNullOrEmpty(officePhone) && officePhone.Contains("Office:"))
						{
							officePhone = src.OfficePhone.Split(':')[1].Trim();
						}

						return officePhone;
					}))
				.ForMember(dst => dst.OfficeFax, map => map.MapFrom(src => src.OfficeFax ?? string.Empty))
				.ForMember(dst => dst.CellPhoneMobile, map => map.MapFrom(
					(src, dest, result) =>
					{
						var cellPhoneMobile = src.CellPhoneMobile;
						if (!string.IsNullOrEmpty(cellPhoneMobile) && cellPhoneMobile.Contains("Office:"))
						{
							cellPhoneMobile = src.CellPhoneMobile.Split(':')[1].Trim();
						}

						return cellPhoneMobile;
					}))
				.ForMember(dst => dst.OLRAgentId, map => map.MapFrom(src => src.OLRAgentId ?? string.Empty))
				.ForMember(dst => dst.AgentPhoto, map => map.MapFrom(src => src.Agent_Photo ?? string.Empty))
				.ForMember(dst => dst.UserType, map => map.MapFrom(src => src.UserType ?? string.Empty));
		}
	}
}

