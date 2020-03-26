using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;

namespace Gabriels.CRM.DataAccessLayer.ListingSearch
{
	class ListingSearchDAL : BaseDataAccessLayer, IListingSearchDAL
	{
		public ListingSearchDAL(ICRMListingAlertSqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public Task<int> ResetListingSearchAsync(int idAppUserContext, int idCampaign, bool reset)
		{
			return ExecuteAsync("usp_CRM_UpdateListingSearch_Reset", new { IdAppUserContext = idAppUserContext, IdCampaign = idCampaign, Reset = reset });
		}

		public Task<int> UpdateListingSearchFiltersAsync(int idAppUserContext, int idCampaign, string serializedSearchParameters)
		{
			return ExecuteAsync("usp_CRM_UpdateListingSearch_SearchParameters", new { IdAppUserContext = idAppUserContext, IdCampaign = idCampaign, SerializedSearchParameters = serializedSearchParameters });
		}
		public Task<int> UpdateListingSearchStatusAsync(int idAppUserContext, int idCampaign, bool status)
		{
			return ExecuteAsync("usp_CRM_UpdateListingSearch_Status", new { IdAppUserContext = idAppUserContext, IdCampaign = idCampaign, Active = status });
		}
	}
}
