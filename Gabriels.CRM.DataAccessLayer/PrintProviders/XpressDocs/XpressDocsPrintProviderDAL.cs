using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs;

namespace Gabriels.CRM.DataAccessLayer.PrintProviders.XpressDocs
{
	internal class XpressDocsPrintProviderDAL : BaseDataAccessLayer, IXpressDocsPrintProviderDAL
	{
		public XpressDocsPrintProviderDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<XpressDocsPrintProviderInfo> GetXpressDocsPrintProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<XpressDocsPrintProviderInfo>("usp_CRM_PrintProvider_GetXpressDocsProviderByIdWebsite", new { idWebsite });
		}
	}
}
