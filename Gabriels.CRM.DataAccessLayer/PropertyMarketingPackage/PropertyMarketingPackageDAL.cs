using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.PropertyMarketingPackage;

namespace Gabriels.CRM.DataAccessLayer.PropertyMarketingPackage
{
	class PropertyMarketingPackageDAL : BaseDataAccessLayer, IPropertyMarketingPackageDAL
	{
		public PropertyMarketingPackageDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<bool> CheckIfListingHasAcceptedPackageRequest(string idListing, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_PMP_GetListingHasAcceptedPackageRequest", new { IdListing = idListing, IdAppUserContext = idAppUserContext });
		}
	}
}
