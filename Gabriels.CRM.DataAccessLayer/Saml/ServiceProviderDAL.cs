using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Saml;

namespace Gabriels.CRM.DataAccessLayer.Saml
{
	internal class ServiceProviderDAL : BaseDataAccessLayer, IServiceProviderDAL
	{
		public ServiceProviderDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<int> GetIdAppUserByEmailAsync(string email, int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail", new { email, idWebsite });
		}
	}
}
