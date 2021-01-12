using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public class ListingSearchTemplatesBL :  BaseBL, IListingSearchTemplatesBL
	{
		private readonly IListingSearchTemplatesDAL _listingSearchTemplatesDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		
		public ListingSearchTemplatesBL(IListingSearchTemplatesDAL listingSearchTemplatesDAL, IApplicationUserProvider applicationUserProvider)
		{
			_listingSearchTemplatesDAL = listingSearchTemplatesDAL;
			_applicationUserProvider = applicationUserProvider;
		}
		public async Task<IEnumerable<ListingSearchTemplate>> GetListingSearchTemplatesAsync(int? idAlertType)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			
			return Mapper.Map<IEnumerable<ListingSearchTemplate>>(await _listingSearchTemplatesDAL.GetListingSearchTemplateAsync(idAlertType, user.CurrentContext.IdAppUserContext));
		}
	}
}
