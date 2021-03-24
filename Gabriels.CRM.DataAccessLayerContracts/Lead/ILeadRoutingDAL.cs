using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.DataAccessLayerContracts.Lead
{
	public interface ILeadRoutingDAL
	{
		Task<int> StartLeadRoutingAsync(int iDLead);
		Task<int> ForwardLeadAsync(int iDLead, string email, int idAppUserContext);
		Task<LeadRoutingInfo> GetLeadRoutingAsync(int idAccount, int idAccountGroup);
		Task<IEnumerable<LeadRoutingTypeInfo>> GetLeadRoutingTypeAsync(int idAccount, int idAccountGroup);
		Task<int> UpdateLeadRoutingConfigurationAsync(bool active, IEnumerable<StringValueInfo> routingAgentList, int routingMode, int idAccount,
			int idAccountGroup, DateTime dateTimeModified);
		Task<IEnumerable<FloorDutyInfo>> GetFloorDutyScheduleAsync(int idAccount, int idAccountGroup,
			DateTime? startDate, DateTime? endDate);
		Task<IEnumerable<AgentRankInfo>> GetAgentsRankedAsync(int idAccount, int idAccountGroup,
			string zip = null, string neighborhood = null, string city = null, string stateAbbr = null,
			string countryAbbr = null);
	}
}
