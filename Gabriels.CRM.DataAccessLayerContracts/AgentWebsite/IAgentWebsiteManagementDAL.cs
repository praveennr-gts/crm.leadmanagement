using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentWebsiteManagementDAL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true);

		Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true);

		Task<SyncedToAffinityInfo> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true);

		Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true);
	}
}
