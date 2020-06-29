using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.ListingDocuments;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.ListingDocuments
{
	class ListingDocumentsDAL : BaseDataAccessLayer, IListingDocumentsDAL
	{
		public ListingDocumentsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public Task<int> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage)
		{
			return ExecuteAsync("usp_DeleteMkAutomationListingDocuments", new { IdMkAutomationPackage = idMkAutomationPackage });
		}

	}
}