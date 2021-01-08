using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.ListingSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;

namespace Gabriels.CRM.DataAccessLayer.ListingSearch
{
	class ListingSearchTemplatesDAL : BaseDataAccessLayer, IListingSearchTemplatesDAL
	{
		public ListingSearchTemplatesDAL(ICRMListingAlertSqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
		: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public async Task<IEnumerable<ListingSearchTemplateInfo>> GetListingSearchTemplateAsync(int? idAlertType, int idAppUserContext)
		{

			return  await QueryAsync<ListingSearchTemplateInfo>("usp_CRM_GetListingSearchTemplates", new { IdAlertType = idAlertType, IdAppUserContext = idAppUserContext });
			
		}
	}
}
