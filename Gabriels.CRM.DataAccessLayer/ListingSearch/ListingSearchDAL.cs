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
		public ListingSearchDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public Task<bool> ResetListingSearchAsync(int idAppUserContext, int idCampaign, bool reset)
		{
			throw new NotImplementedException();
		}

		public Task<bool> UpdateListingSearchFiltersAsync(int idAppUserContext, int idCampaign, string serializedSearchParameters)
		{
			throw new NotImplementedException();
		}

		public Task<bool> UpdateListingSearchStatusAsync(int idAppUserContext, int idCampaign, bool status)
		{
			throw new NotImplementedException();
		}
	}
}
