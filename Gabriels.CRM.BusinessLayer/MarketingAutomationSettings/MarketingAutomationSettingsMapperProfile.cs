using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.DataAccessLayer.Entities.MarketingAutomationSettings;

namespace Gabriels.CRM.BusinessLayer.MarketingAutomationSettings
{
	public class MarketingAutomationSettingsMapperProfile : Profile
	{
		public MarketingAutomationSettingsMapperProfile()
		{
			CreateMap<MarketingAutomationSettingInfo, MarketingAutomationSetting>();
		}
	}
}
