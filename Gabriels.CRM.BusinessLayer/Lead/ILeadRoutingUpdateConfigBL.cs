using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ILeadRoutingUpdateConfigBL
	{
		Task<bool> UpdateLeadRoutingConfigurationAsync(LeadRouting leadRouting, DateTime dateTimeModified);
		Task<IEnumerable<FloorDuty>> GetFloorDutyScheduleAsync(DateTime? startDate = null, DateTime? endDate= null);
	}
}
