using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using System.Net;
using System.Threading.Tasks;
using System.Web;

namespace Gabriels.CRM.DataAccessLayer.WebsiteSettings
{
	public class WebsiteSettingsDAL : BaseDataAccessLayer, IWebsiteSettingsDAL
	{
		public WebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> GetIdWebsiteByDomainAsync(string domain)
		{
            //TODO: remove HttpContext from DAL level in future refactor.
            domain = domain == null ? HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()] : domain;
			var result = await QueryFirstOrDefaultAsync<int>("usp_Configuration_GetIdWebsiteByDomain", new
			{
				Domain = domain
			});

			return result;
		}

		public async Task<SiteSettingsInfo> GetWebsiteSettingsByIdWebsiteAsync(int idWebsite)
		{
			var result = await QueryFirstOrDefaultAsync<SiteSettingsInfo>("usp_Configuration_GetWebsiteSettingsById", new
			{
				IdWebsite = idWebsite
			});

			return result;
		}
	}
}
