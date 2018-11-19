using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;

namespace Gabriels.CRM.DataAccessLayer.PropertyWebsite
{
	class PropertyWebsiteDAL: BaseDataAccessLayer, IPropertyWebsiteDAL
	{
		public PropertyWebsiteDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<PropertyWebsiteDataInfo> GetPropertyWebsiteAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>("usp_Listing_GetPropertyWebsite", new { IdListing = idListing });
		}
	}
}
