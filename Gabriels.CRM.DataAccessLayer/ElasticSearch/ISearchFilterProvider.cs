using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.ElasticSearch
{
	interface ISearchFilterProvider
	{
		QueryContainer GetAccountFilter(int idAccountGroup, int idClient, int? idAccount);

		QueryContainer GetIdAgentFilter(string idAgent);
	}
}
