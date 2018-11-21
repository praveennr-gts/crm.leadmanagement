using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop;

namespace Gabriels.CRM.DataAccessLayer.Saml.Dotloop
{
	internal class DotloopServiceProviderDAL : BaseDataAccessLayer, IDotloopServiceProviderDAL
	{
		public DotloopServiceProviderDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<DotloopServiceProviderInfo> GetServiceProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<DotloopServiceProviderInfo>("usp_CRM_SAML_GetDotloopServiceProviderByIdWebsite", new { idWebsite });
		}	
	}
}
