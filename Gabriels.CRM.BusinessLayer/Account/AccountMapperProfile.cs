using System;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AccountMapperProfile : Profile
	{
		public AccountMapperProfile()
		{
			CreateMap<WebsiteInfo, Website>()
				.ForMember(dst => dst.WebsiteName,
					map => map.MapFrom(src =>
						!string.IsNullOrEmpty(src.WebsiteUrl)
							? src.WebsiteUrl.Replace("www.", string.Empty).Replace(".com", string.Empty)
							: null))
				.ForMember(dst => dst.WebsiteDisplayName, map => map.MapFrom(src => src.WebsiteName));

			CreateMap<ApplicationUserInfo, ApplicationUser>()
				.ForMember(dst => dst.RecordType, map => map.MapFrom(src => (RecordType)src.RecordType))
				.ForMember(dst => dst.AppUserName, map => map.MapFrom(src => src.FirstName + " " + src.LastName))
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.AuthenticationToken))
				.ForMember(dst => dst.RegionalIdClientsForListings, map => map.MapFrom(
					(src, dest, result) => { return src.RegionalIdClientsForListings?.Select(c => c.Value); }))
				.ForMember(dst => dst.MobilePhone, map => map.MapFrom((src, dest, result) =>
				{
					if (!(string.IsNullOrEmpty(src.SecondaryPhone)) && src.SecondaryPhoneType == (int)PhoneTypes.Mobile)
					{
						return src.SecondaryPhone;
					}
					if (!(string.IsNullOrEmpty(src.PrimaryPhone)) && src.PrimaryPhoneType == (int)PhoneTypes.Mobile)
					{
						return src.PrimaryPhone;
					}
					return string.Empty;
				}))
				.ForMember(dst => dst.OfficePhone, map => map.MapFrom((src, dest, result) =>
				{
					if (!(string.IsNullOrEmpty(src.SecondaryPhone)) && src.SecondaryPhoneType == (int)PhoneTypes.Work)
					{
						return src.SecondaryPhone;
					}
					if (!(string.IsNullOrEmpty(src.PrimaryPhone)) && src.PrimaryPhoneType == (int)PhoneTypes.Work)
					{
						return src.PrimaryPhone;
					}
					return string.Empty;
				}));

			CreateMap<AppUserInfo, AppUser>()
				.ForMember(dst => dst.FirstName, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.FirstName) ? src.FirstName.Trim() : string.Empty))
				.ForMember(dst => dst.LastName, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.LastName) ? src.LastName.Trim() : string.Empty))
				.ForMember(dst => dst.Email, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Email) ? src.Email.Trim() : string.Empty))
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser ?? -1))
				.ForMember(dst => dst.IdRecord, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.IdRecord) ? src.IdRecord.Trim() : string.Empty))
				.ForMember(dst => dst.RecordType, map => map.MapFrom(src => src.RecordType ?? 0))
				.ForMember(dst => dst.ReplyToEmail, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.ReplyToEmail) ? src.ReplyToEmail.Trim() : string.Empty))
				.ForMember(dst => dst.Active, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Active) && src.Active == "Y"))
				.ForMember(dst => dst.LeadRoutingEnabled, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.LeadRoutingEnabled) && src.LeadRoutingEnabled == "Y"));

			CreateMap<UserInfo, User>();

			CreateMap<AgentInfo, Agent>()
				.ForMember(dst => dst.AgentName, map => map.MapFrom((src, dest, result) =>
				{
					var agentName = src.AgentName;
					if (string.IsNullOrWhiteSpace(agentName))
					{
						agentName = string.Format("{0} {1}",
							(!string.IsNullOrWhiteSpace(src.AgentNameFirst) ? src.AgentNameFirst : string.Empty),
							(!string.IsNullOrWhiteSpace(src.AgentNameLast) ? src.AgentNameLast : string.Empty));
					}

					return agentName?.Trim();
				}))
				.ForMember(dst => dst.Active, map => map.MapFrom(src =>
					string.Compare(src.Active, "Y", StringComparison.InvariantCultureIgnoreCase)));

			CreateMap<ProfileVideo, ProfileVideoInfo>()
				.ForMember(dst => dst.IdAppUserProfileVideo, map => map.MapFrom(
					src => src.VideoId.HasValue && src.VideoId.Value > 0 ? src.VideoId.Value : (int?) null))
				.ForMember(dst => dst.IdLanguage, map => map.MapFrom(src => src.IdLanguage))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title.Trim()))
				.ForMember(dst => dst.PreviewImage, map => map.MapFrom(src => src.PreviewImage))
				.ForMember(dst => dst.VideoUrl, map => map.MapFrom(src => src.VideoUrl));

			CreateMap<ProfileVideoInfo, ProfileVideo>()
				.ForMember(dst => dst.VideoId, map => map.MapFrom(src => src.IdAppUserProfileVideo));

			CreateMap<ServiceAreaInfo, ServiceArea>().ReverseMap();

			CreateMap<ServiceAreaInfo, ServiceArea>();

			CreateMap<TestimonialInfo, Testimonial>().ReverseMap();

			CreateMap<TestimonialInfo, Testimonial>();

			CreateMap<PressInfo, Press>().ReverseMap();

			CreateMap<PressInfo, Press>();

			CreateMap<OfficeInfo, Office>();

			CreateMap<RegionInfo, Region>();

			CreateMap<SalesPipelineInfo, SalesPipeline>();

			CreateMap<RentalsPipelineInfo, RentalsPipeline>();

			CreateMap<ResetTokenInfo, ResetToken>();
		}
	}
}
