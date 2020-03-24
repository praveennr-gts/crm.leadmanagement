using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public interface IContactsByIdCampaignSearcher
	{
		Task<IEnumerable<LeadSuggestResult>> GetAsync(int IdCampaign);
	}
}
