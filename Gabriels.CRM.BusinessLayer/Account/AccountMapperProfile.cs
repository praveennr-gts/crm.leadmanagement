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
					.ForMember(dst => dst.WebsiteName, map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.WebsiteUrl)
																							? src.WebsiteUrl.Replace("www.", "").Replace(".com", "")
																							: null))
					.ForMember(dst => dst.WebsiteDisplayName, map => map.MapFrom(src => src.WebsiteName));

			CreateMap<ApplicationUserInfo, ApplicationUser>()
				.ForMember(dst => dst.GoogleSyncEnabled, map => map.MapFrom(src => src.GoogleSyncEnabled == "Y"))
				.ForMember(dst => dst.RecordType, map => map.MapFrom(src => (RecordType)src.RecordType))
				.ForMember(dst => dst.AppUserName, map => map.MapFrom(src => src.FirstName + " " + src.LastName))
				.ForMember(dst => dst.HeaderLogo, map => map.MapFrom(src => src.TemplateHeaderLogo))
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.AuthenticationToken))
				.ForMember(dst => dst.IdUser, map => map.ResolveUsing(src =>
				{
					switch ((RecordType)src.RecordType)
					{
						case RecordType.Agent:
						case RecordType.Consultant:
						case RecordType.Manager:
						case RecordType.TeamMember:
							return src.IdRecord;
						case RecordType.Broker:
							return string.Format("{0}-{1}", src.IdAccount, "admin");
					}
					return string.Empty;
				}))
				.AfterMap((src, dst) =>
				{
					dst.IdAgent = dst.RecordType == RecordType.Agent || dst.RecordType == RecordType.Consultant
								|| dst.RecordType == RecordType.Manager || dst.RecordType == RecordType.TeamMember 
									? dst.IdUser : null;
				});
			CreateMap<AgentInfo, Agent>();
		}
	}
}
