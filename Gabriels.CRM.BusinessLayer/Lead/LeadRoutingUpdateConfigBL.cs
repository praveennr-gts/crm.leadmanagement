using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadRoutingUpdateConfigBL : BaseBL, ILeadRoutingUpdateConfigBL
	{
		private readonly ILeadRoutingDAL _leadRoutingDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public LeadRoutingUpdateConfigBL(ILeadRoutingDAL leadRoutingDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_leadRoutingDAL = leadRoutingDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<bool> UpdateLeadRoutingConfigurationAsync(LeadRouting leadRouting, DateTime dateTimeModified)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var timeModified = _timeZoneBL.ConvertToServerTimeZone(dateTimeModified,
				(dateTimeModified.ToUniversalTime() - dateTimeModified).Minutes);
			var routingAgentList = (leadRouting.RoutingAgentList != null && leadRouting.RoutingAgentList.Any()
				? leadRouting.RoutingAgentList
				: new List<string>()).Select(id => new StringValueInfo { Value = id }).ToList();

			return await _leadRoutingDAL.UpdateLeadRoutingConfigurationAsync(leadRouting.Active, routingAgentList,
				       leadRouting.RoutingMode, user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup, (DateTime)timeModified) > 0;
		}

		public async Task<IEnumerable<FloorDuty>> GetFloorDutyScheduleAsync(DateTime? startDate = null, DateTime? endDate = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serverStartDate = _timeZoneBL.ConvertToServerTimeZone(startDate, user.UTCOffsetMinutes);
			var serverEndDate = _timeZoneBL.ConvertToServerTimeZone(endDate, user.UTCOffsetMinutes);

			return Mapper.Map<IEnumerable<FloorDuty>>(
				await _leadRoutingDAL.GetFloorDutyScheduleAsync(user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup, serverStartDate, serverEndDate));
		}
	}
}
