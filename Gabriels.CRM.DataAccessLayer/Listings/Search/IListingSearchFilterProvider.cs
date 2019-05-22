using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	interface IListingSearchFilterProvider
	{
		QueryContainer GetAccountFilter(int idAccountGroup, int idClient, int? idAccount);

		QueryContainer GetIdAgentFilter(string idAgent);

		QueryContainer GetShowOnlyBrokersFilter(string idBrokerPartial);

		QueryContainer GetRecordTypeFilter(string type);

		QueryContainer GetIdWebArrayFilter(string[] idWebArray);
	}
}
