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
				.ForMember(dst => dst.Login, map => map.MapFrom(src => src.Login ?? ""))
				.ForMember(dst => dst.UserID, map => map.MapFrom(src => src.UserID ?? ""))
				.ForMember(dst => dst.UId, map => map.MapFrom(src => src.AgentLinkID ?? ""))
				.ForMember(dst => dst.FirstName, map => map.MapFrom(src => src.FirstName ?? ""))
				.ForMember(dst => dst.LastName, map => map.MapFrom(src => src.LastName ?? ""))
				.ForMember(dst => dst.EmailAddress, map => map.MapFrom(src => src.EmailAddress ?? ""))
				.ForMember(dst => dst.OfficeName, map => map.MapFrom(src => src.OfficeName ?? ""))
				.ForMember(dst => dst.CompanyID, map => map.MapFrom(src => src.CompanyID ?? ""))
				.ForMember(dst => dst.OfficeID, map => map.MapFrom(src => src.OfficeLinkId ?? ""))
				.ForMember(dst => dst.OfficeAddress1, map => map.MapFrom(src => src.OfficeAddress1 ?? ""))
				.ForMember(dst => dst.OfficeCity, map => map.MapFrom(src => src.OfficeCity ?? ""))
				.ForMember(dst => dst.OfficeState, map => map.MapFrom(src => src.OfficeState ?? ""))
				.ForMember(dst => dst.OfficeZip, map => map.MapFrom(src => src.OfficeZip ?? ""))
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
				.ForMember(dst => dst.OfficeFax, map => map.MapFrom(src => src.OfficeFax ?? ""))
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
				.ForMember(dst => dst.OLRAgentId, map => map.MapFrom(src => src.OLRAgentId ?? ""))
				.ForMember(dst => dst.AgentPhoto, map => map.MapFrom(src => src.Agent_Photo ?? ""))
				.ForMember(dst => dst.UserType, map => map.MapFrom(src => src.UserType ?? ""));
		}
	}
}

