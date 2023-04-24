using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class AgentWebsiteManagementBL : BaseBL, IAgentWebsiteManagementBL
	{
		private readonly IAgentWebsiteManagementDAL _agentWebsiteManagementDAL;

		public AgentWebsiteManagementBL(IAgentWebsiteManagementDAL agentWebsiteManagementDAL)
		{
			_agentWebsiteManagementDAL = agentWebsiteManagementDAL;
		}

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser)
		{
			return await _agentWebsiteManagementDAL.HasWebsiteChangedSincePublish(idAppUser);
		}

		public async Task<bool> IsPaymentCompleted(int idAppUser)
		{
			return await _agentWebsiteManagementDAL.IsPaymentCompleted(idAppUser);
		}

		public async Task<bool> MarkWebsiteToBeSyncedToAffinity(int idAppUser)
		{
			return await _agentWebsiteManagementDAL.MarkWebsiteToBeSyncedToAffinity(idAppUser) > 0;
		}

		public async Task<DateTime?> GetLastPublishDate(int idAppUser)
		{
			return await _agentWebsiteManagementDAL.GetLastPublishDate(idAppUser);
		}
	}
}
