using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using Nest;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadStatsBL: BaseBL, ILeadStatsBL
	{
		private readonly IConfigurationDAL _configurationDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ILeadStatsDAL _leadStatsDAL;

		public LeadStatsBL(IApplicationUserProvider applicationUserProvider, ILeadStatsDAL leadStatsDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_leadStatsDAL = leadStatsDAL;
		}

		public LeadStatsBL(IConfigurationDAL configurationDAL)
		{
			_configurationDAL = configurationDAL;
		}

		public async Task<IEnumerable<LeadStatsCount>> GetContactStatusCountAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<IEnumerable<LeadStatsCount>>(
				await _leadStatsDAL.GetContactStatusCountAsync(user.CurrentContext.IdAppUserContext));
		}

		public async Task<IEnumerable<LatestLeadCount>> GetLatestLeadCountAsync(int mode, int idContactStatus = 0, string idAgent = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgentPassed = !string.IsNullOrWhiteSpace(idAgent) ? idAgent : null;

			var result = await _leadStatsDAL.GetLatestLeadCountAsync(user.CurrentContext.IdAppUserContext, mode,
				idContactStatus, idAgentPassed);
			return Mapper.Map<IEnumerable<LatestLeadCount>>(result);
		}

		public async Task<IEnumerable<LeadType>> GetLeadTypeAsync(int idAccountGroup, int idAccount, string websiteName = null)
		{
			var results = await _configurationDAL.GetLeadTypesAsync(idAccountGroup, idAccount);
			var leadType = Mapper.Map<IEnumerable<LeadType>>(results).ToList();

			var useWebsiteNameForWebLeadType = !string.IsNullOrEmpty(websiteName) &&
			                                   idAccountGroup != 10 &&
			                                   idAccountGroup != 170;
			foreach (var t in leadType)
			{
				t.Name = useWebsiteNameForWebLeadType && t.IdLeadType == 10 ? websiteName : t.Name;
			}

			return leadType;
		}

		public async Task<IEnumerable<ActivitySummary>> GetAgentActivitySummaryAsync(int timeUnit, string idTeam,
			int idContactStatus)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var results = await _leadStatsDAL.GetAgentActivitySummaryAsync(timeUnit, idTeam, idContactStatus, user.IdAgent,
				user.IdAccountGroup, user.IdAccount);
			return Mapper.Map<IEnumerable<ActivitySummary>>(results);
		}

		public async Task<IEnumerable<LaunchStatus>> GetCustomerAllStatusAsync()
		{
			var results = await _leadStatsDAL.GetCustomerAllStatusAsync();
			return Mapper.Map<IEnumerable<LaunchStatus>>(results);
		}

		public async Task<IEnumerable<CustomerDocumentTypes>> GetCustomerDocumentTypesAsync()
		{
			var result = await _leadStatsDAL.GetCustomerDocumentTypesAsync();
			return Mapper.Map<IEnumerable<CustomerDocumentTypes>>(result);
		}

		public async Task<bool> UpdateContactStatusAsync(int idContact, int idContactStatus, string reason,
			string competitor, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _leadStatsDAL.UpdateContactStatusAsync(idContact, idContactStatus,
				user.CurrentContext.IdAppUserContext, reason, competitor, comments) > 0;
		}
	}
}
	