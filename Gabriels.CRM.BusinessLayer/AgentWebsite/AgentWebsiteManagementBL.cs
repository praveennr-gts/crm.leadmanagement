using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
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
			=> await _agentWebsiteManagementDAL.HasWebsiteChangedSincePublish(idAppUser);

		public async Task<bool> IsPaymentCompleted(int idAppUser)
			=> await _agentWebsiteManagementDAL.IsPaymentCompleted(idAppUser);	

        public async Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser)
        {
            var result = await _agentWebsiteManagementDAL.MarkWebsiteToBeSyncedToAffinity(idAppUser);
            return Mapper.Map<SyncedToAffinity>(result);
        }

        public async Task<DateTime?> GetLastPublishDate(int idAppUser)
			=> await _agentWebsiteManagementDAL.GetLastPublishDate(idAppUser);
	}
}
