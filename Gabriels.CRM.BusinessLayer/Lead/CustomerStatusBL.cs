using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class CustomerStatusBL : BaseBL, ICustomerStatusBL
	{
		private readonly ILeadStatsDAL _leadStatsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		
		public CustomerStatusBL(ILeadStatsDAL leadStatsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_leadStatsDAL = leadStatsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<IEnumerable<GTSCustomerLaunchStatus>> GetCustomerStatusByIdAsync(int idLead)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = (await _leadStatsDAL.GetCustomerStatusByIdAsync(idLead)).ToList();
			var results = new List<GTSCustomerLaunchStatus>();
			var temp = new List<KeyValuePair<string, DateTime>>();

			temp.AddRange(result.Select(item => new KeyValuePair<string, DateTime>(item.Name, item.DateCreated)));
			temp.Add(new KeyValuePair<string, DateTime>("PresentTime", DateTime.Now));

			if (temp.Count <= 1)
				return results;

			for (var j = 0; j < temp.Count - 1; j++)
			{
				var duration = (temp[j + 1].Value.Subtract(temp[j].Value)).Days;
				if (temp[j].Key == "LAUNCH")
				{
					duration = 0;
				}

				results.Add(new GTSCustomerLaunchStatus
				{
					Status = temp[j].Key,
					Duration = duration,
					Date = _timeZoneBL.ConvertDateTimeToString(
						       _timeZoneBL.ConvertToLocalDateTime(temp[j].Value, user.UTCOffsetMinutes), "M/d/yyyy") ?? string.Empty
				});
			}

			return results;
		}

		public async Task<bool> UpdateLaunchStatusAsync(int idLead, int idLaunchStatus, string dateCreated)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var date = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(dateCreated), user.UTCOffsetMinutes);
			return await _leadStatsDAL.UpdateLaunchStatusAsync(idLead, idLaunchStatus, date) > 0;
		}

		public async Task<IEnumerable<LatestLeadMessage>> GetLatestLeadMessageAsync(int timeUnit, int recordCount, string orderBy, bool orderAscending, bool dataFromLog)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var latestLeadMessageInfoResults =
				await _leadStatsDAL.GetLatestLeadMessageAsync(user.CurrentContext.IdAppUserContext, recordCount, timeUnit, orderBy, orderAscending, dataFromLog);

			var results = Mapper.Map<IEnumerable<LatestLeadMessage>>(latestLeadMessageInfoResults).ToList();

			foreach (var leadMessage in results)
			{
				if (string.IsNullOrEmpty(leadMessage.LeadAggregationSource) || leadMessage.LeadAggregationSource.ToLower() == "web")
				{
					leadMessage.LeadAggregationSource = user.Website.WebsiteName.ToUpper();
					leadMessage.SEOUrl = $"http://{user.Website.WebsiteUrl}/id/{leadMessage.IdRecord}";
				}

				leadMessage.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(leadMessage.DateCreated, user.UTCOffsetMinutes),
					"M/d/yyyy h:mm tt") ?? string.Empty;
			}

			return results;
		}
	}
}
