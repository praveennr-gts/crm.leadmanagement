using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IAgentWebsiteManagementBL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser);

		Task<bool> IsPaymentCompleted(int idAppUser);

		Task<string> MarkWebsiteToBeSyncedToAffinity(int idAppUser);

		Task<DateTime?> GetLastPublishDate(int idAppUser);
	}
}
