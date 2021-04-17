using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;

namespace Gabriels.CRM.BusinessLayer.WebsiteSettings
{
	public class WebsiteSettingsMapperProfile : Profile
	{
		public WebsiteSettingsMapperProfile()
		{
			CreateMap<SiteSettingsInfo, SiteSettings>()
				.ForMember(dst => dst.Theme, map => map.MapFrom((src, dest, result) => src.ThemeName));
		}
	}
}
