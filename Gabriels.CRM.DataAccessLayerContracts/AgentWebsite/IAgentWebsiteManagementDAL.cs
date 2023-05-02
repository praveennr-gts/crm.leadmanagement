using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentWebsiteManagementDAL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser);

		Task<bool> IsPaymentCompleted(int idAppUser);

		Task<int> MarkWebsiteToBeSyncedToAffinity(int idAppUser);

		Task<DateTime?> GetLastPublishDate(int idAppUser);
	}
}
