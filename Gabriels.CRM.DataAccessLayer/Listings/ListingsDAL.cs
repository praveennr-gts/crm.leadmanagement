using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDAL : BaseDataAccessLayer, IListingsDAL
	{
		public ListingsDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
		{
			await ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate", new { IdListing = idListing, IdEmailTemplate = idEmailTemplate });
		}
	}
}
