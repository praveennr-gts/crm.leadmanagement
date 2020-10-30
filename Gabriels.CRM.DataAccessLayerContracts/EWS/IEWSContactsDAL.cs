using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;

namespace Gabriels.CRM.DataAccessLayerContracts.EWS
{
	[Intercept(InterceptorService.Security)]
	
	public interface IEWSContactsDAL
	{
		Task<IEnumerable<CrmContactInfo>> GetDeletedCrmContactsAsync(int idAppUserContext, int syncProviderType);

		Task<bool> ShouldSyncXcelerateToExchange(
														string accountHierarchy,
														string idAgent,
														DateTime? startDateModified,
														DateTime endDateModidified);
		Task<bool> UpdateContactExternalSyncIdAsync(string authenticationToken, int idContact, string externalSyncId, int syncProviderType);
		Task<bool> UpdateContactAsync(int idAppUserContext,
									int IdContact,
									DateTime? DateModified,
									int syncProviderType,
									string name = null,
									string email = null,
									string phone = null);
		Task<int> AddContactAsync(string idAgent,
									int idAccount,
									int idAccountGroup,
									int idAppUser,
									string name,
									string email,
									string phone,
									string externalSyncId,
									DateTime DateModified,
									int syncProviderType);
		Task<bool> DeleteContactAsync(int idAppUserContext, int idContact, DateTime? dateModified, int syncProviderType);

	}
}