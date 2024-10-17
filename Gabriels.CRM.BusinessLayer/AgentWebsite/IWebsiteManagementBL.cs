using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IWebsiteManagementBL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true);

		Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true);

		Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true);

		Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true);

		Task<bool> SaveFooterTextAsync(int idAppUser, string footerText);

		Task<string> GetFooterTextAsync(int idAppUser);

		Task<string> GetSSLTicketStatusAsync(int idAppUser);
	}
}
