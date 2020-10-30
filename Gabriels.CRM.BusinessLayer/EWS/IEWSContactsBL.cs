using Gabriels.CRM.BusinessLayer.Entities.EWS;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EWS
{
	public interface IEWSContactsBL
	{
		Task<bool> ShouldSyncXcelerateToExchange(DateTime? startDateModified, DateTime endDateModidified);
		Task<IEnumerable<CrmContact>> GetCrmContactsAsync(int syncProviderType);
		Task<bool> UpdateContactExternalSyncIdAsync(int idContact, string externalSyncId, int syncProviderType);
		Task<bool> UpdateContactAsync(int idContact,
									DateTime? dateModified,
									int syncProviderType,
									string name = null,
									string email = null,
									string phone = null);

		Task<int> AddContactAsync(string name,
									string email,
									string phone,
									string externalSyncId,
									DateTime dateModified,
									int syncTypeProvider);

		Task<bool> DeleteContactAsync(int idContact, DateTime? dateModified, int syncProviderType);



	}
}