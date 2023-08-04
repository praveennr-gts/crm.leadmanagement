using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentWebsiteManagementDAL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser);

		Task<bool> IsPaymentCompleted(int idAppUser);

		Task<SyncedToAffinityInfo> MarkWebsiteToBeSyncedToAffinity(int idAppUser);

		Task<DateTime?> GetLastPublishDate(int idAppUser);
	}
}
