using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ILeadRoutingBL
	{
		Task<bool> StartLeadRoutingAsync(int idLead);
		Task<bool> ForwardLeadAsync(int idLead, string email, int idAppUserContext);
		Task<LeadRouting> GetLeadRoutingAsync();
		Task<IEnumerable<LeadRoutingType>> GetLeadRoutingTypeAsync();
		Task<IEnumerable<AgentRank>> GetAgentsRankedAsync(string zip = null, string neighborhood = null,
			string city = null, string stateAbbr = null, string countryAbbr = null);
	}
}
