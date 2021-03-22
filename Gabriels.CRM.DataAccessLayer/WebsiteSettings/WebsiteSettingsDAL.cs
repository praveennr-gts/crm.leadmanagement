using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;

namespace Gabriels.CRM.DataAccessLayer.WebsiteSettings
{
	public class WebsiteSettingsDAL : BaseDataAccessLayer, IWebsiteSettingsDAL
	{
		public WebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public int GetIdWebsiteByDomain(string domain)
		{
			var result = QueryFirstOrDefault<int>("usp_Configuration_GetIdWebsiteByDomain", new
			{
				Domain = domain
			});

			return result;
		}

		public SiteSettingsInfo GetWebsiteSettingsByIdWebsite(int idWebsite)
		{
			var result = QueryFirstOrDefault<SiteSettingsInfo>("usp_Configuration_GetWebsiteSettingsById", new
			{
				IdWebsite = idWebsite
			});

			return result;
		}
	}
}
