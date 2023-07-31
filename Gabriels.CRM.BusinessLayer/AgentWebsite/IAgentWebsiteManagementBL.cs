using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public interface IAgentWebsiteManagementBL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser);

		Task<bool> IsPaymentCompleted(int idAppUser);

		Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser);

		Task<DateTime?> GetLastPublishDate(int idAppUser);
	}
}
