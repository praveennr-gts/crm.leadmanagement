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
					.ForMember(dst => dst.WebsiteName, map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.WebsiteUrl)
																							? src.WebsiteUrl.Replace("www.", "").Replace(".com", "")
																							: null))
					.ForMember(dst => dst.WebsiteDisplayName, map => map.MapFrom((src, dest, result) => src.WebsiteName));

			CreateMap<ApplicationUserInfo, ApplicationUser>()
				.ForMember(dst => dst.RecordType, map => map.MapFrom((src, dest, result) => (RecordType)src.RecordType))
				.ForMember(dst => dst.AppUserName, map => map.MapFrom((src, dest, result) => src.FirstName + " " + src.LastName))
				.ForMember(dst => dst.Token, map => map.MapFrom((src, dest, result) => src.AuthenticationToken))
				.ForMember(dst => dst.IdUser, map => map.MapFrom((src, dest, result) =>
				{
					switch ((RecordType)src.RecordType)
					{
						case RecordType.Agent:
							return src.IdRecord;
						case RecordType.Broker:
							return string.Format("{0}-{1}", src.IdAccount, "admin");
					}
					return string.Empty;
				}))
				.ForMember(dst => dst.RegionalIdClientsForListings, map => map.MapFrom((src, dest, result) =>
				{
					return src.RegionalIdClientsForListings?.Select(c => c.Value);
				}))
				.AfterMap((src, dst) =>
				{
					dst.IdAgent = dst.RecordType == RecordType.Agent
									? dst.IdUser : null;
				});

			CreateMap<AppUserInfo, AppUser>()
				.ForMember(dst => dst.FirstName, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.FirstName) ? src.FirstName.Trim() : string.Empty))
				.ForMember(dst => dst.LastName, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.LastName) ? src.LastName.Trim() : string.Empty))
				.ForMember(dst => dst.Email, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.Email) ? src.Email.Trim() : string.Empty))

				.ForMember(dst => dst.IdAppUser, map => map.MapFrom((src, dest, result) => src.IdAppUser ?? -1))
				.ForMember(dst => dst.IdRecord, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.IdRecord) ? src.IdRecord.Trim() : string.Empty))

				.ForMember(dst => dst.RecordType, map => map.MapFrom((src, dest, result) => src.RecordType ?? 0))
				.ForMember(dst => dst.ReplyToEmail, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.ReplyToEmail) ? src.ReplyToEmail.Trim() : string.Empty))

				.ForMember(dst => dst.Active, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.Active) && src.Active == "Y"))
				.ForMember(dst => dst.LeadRoutingEnabled, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.LeadRoutingEnabled) && src.LeadRoutingEnabled == "Y"));
			
			CreateMap<UserInfo, User>();

			CreateMap<AgentInfo, Agent>()
				.ForMember(dst => dst.AgentName, map => map.MapFrom((src, dest, result) =>
				{
					var agentName = src.AgentName;
					if (string.IsNullOrEmpty(agentName))
					{
						agentName = (!string.IsNullOrEmpty(src.AgentNameFirst) ? src.AgentNameFirst : "") + " " + (!string.IsNullOrEmpty(src.AgentNameLast) ? src.AgentNameLast : "");
					}
					return agentName.Trim();
				}));

			CreateMap<RegionInfo, Region>();
			CreateMap<AdminToolTokenInfo, AdminToolToken>();
		}
	}
}
