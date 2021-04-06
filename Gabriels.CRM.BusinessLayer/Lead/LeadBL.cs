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
	public class LeadBL : BaseBL, ILeadBL
	{
		private readonly ILeadDAL _leadDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public LeadBL(ILeadDAL leadDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_leadDAL = leadDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public LeadBL(ILeadDAL leadDAL)
		{
			_leadDAL = leadDAL;
		}

		public async Task<IEnumerable<Customer>> GetCustomerInfoAsync(int idLead)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = (await _leadDAL.GetCustomerInfoAsync(idLead)).ToList();
			foreach (var item in result)
			{
				item.EstimatedLaunchDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(item.EstimatedLaunchDate, user.UTCOffsetMinutes), "M/d/yyyy");
			}

			return Mapper.Map<IEnumerable<Customer>>(result);
		}

		public async Task<bool> UpdateCustomerInfoAsync(int idLead, string idAgentSales, string idAgentCsm, int idContractTerm, int idWebsite, int implementationCycle, int implementationType,
			int? monthlyAdvanceAgentWebsite = null, int? poweringAffinity = null, int? poweringXcelerate = null, int? implementationAffinity = null,
			int? implementationXcelerate = null, int? customerTier = null, string betaSiteUrl = null, string productionLaunchUrl = null, string estimatedLaunchDate = null)
		{
			return await _leadDAL.UpdateCustomerInfoAsync(idLead, idAgentSales, idAgentCsm, idContractTerm, idWebsite,
				implementationCycle,
				implementationType, monthlyAdvanceAgentWebsite, poweringAffinity, poweringXcelerate,
				implementationAffinity, implementationXcelerate,
				customerTier, betaSiteUrl, productionLaunchUrl, estimatedLaunchDate) > 0;
		}
	}
}
