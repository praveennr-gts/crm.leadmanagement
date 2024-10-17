using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class WebsiteManagementBL : BaseBL, IWebsiteManagementBL
	{
		private readonly IWebsiteManagementDAL _websiteManagementDAL;

		public WebsiteManagementBL(IWebsiteManagementDAL websiteManagementDAL)
		{
			_websiteManagementDAL = websiteManagementDAL;
		}

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.HasWebsiteChangedSincePublish(idAppUser, isAgent);

		public async Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.IsPaymentCompleted(idAppUser, isAgent);

		public async Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true)
		{
			var result = await _websiteManagementDAL.MarkWebsiteToBeSyncedToAffinity(idAppUser, isAgent);
			return Mapper.Map<SyncedToAffinity>(result);
		}

		public async Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.GetLastPublishDate(idAppUser, isAgent);

		public async Task<bool> SaveFooterTextAsync(int idAppUser, string footerText)
			=> await _websiteManagementDAL.SaveFooterTextAsync(idAppUser, footerText) > 0;

		public async Task<string> GetFooterTextAsync(int idAppUser)
			=> await _websiteManagementDAL.GetFooterTextAsync(idAppUser);

		public async Task<string> GetSSLTicketStatusAsync(int idAppUser)
		{
			var Status = (SSLTicketStatus)await _websiteManagementDAL.GetSSLTicketStatusAsync(idAppUser);
			return Status.GetEnumDescription();
		}
	}
}
