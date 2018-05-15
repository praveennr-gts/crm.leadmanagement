using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs;

namespace Gabriels.CRM.DataAccessLayer.PrintProviders.XpressDocs
{
	internal class XpressDocsPrintProviderDAL : BaseDataAccessLayer, IXpressDocsPrintProviderDAL
	{
		public async Task<XpressDocsPrintProviderInfo> GetXpressDocsPrintProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryAsync(async connection => await connection.QueryFirstOrDefaultAsync<XpressDocsPrintProviderInfo>("usp_CRM_PrintProvider_GetXpressDocsProviderByIdWebsite", new { idWebsite }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));
		}
	}
}
