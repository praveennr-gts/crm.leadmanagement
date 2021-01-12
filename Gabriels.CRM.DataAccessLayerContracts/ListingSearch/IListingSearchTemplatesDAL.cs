using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.ListingSearch;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingSearch
{
	public interface IListingSearchTemplatesDAL
	{
		Task<IEnumerable<ListingSearchTemplateInfo>> GetListingSearchTemplateAsync(int? idAlertType, int idAppUserContext);
	}
}
