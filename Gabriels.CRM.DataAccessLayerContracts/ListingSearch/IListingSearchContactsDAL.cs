using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingSearch
{
	public interface IListingSearchContactsDAL
	{
		Task<IEnumerable<int>> GetContactsByIdCampaign(int idCampaign, int idAppUserContext);
	}
}
