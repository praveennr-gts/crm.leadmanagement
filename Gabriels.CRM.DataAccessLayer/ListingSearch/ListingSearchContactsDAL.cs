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
	class ListingSearchContactsDAL : BaseDataAccessLayer, IListingSearchContactsDAL
	{
		public ListingSearchContactsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
		: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public async Task<IEnumerable<int>> GetContactsByIdCampaign(int idCampaign, int idAppUserContext)
		{
			return await QueryAsync<int>("usp_CRM_GetContactIdsByIdCampaign", new { IdCampaign = idCampaign, IdAppUserContext = idAppUserContext });
		}
	}
}
