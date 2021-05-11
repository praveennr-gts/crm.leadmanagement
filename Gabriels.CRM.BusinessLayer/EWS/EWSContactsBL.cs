using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.EWS;
using Gabriels.CRM.BusinessLayer.EWS.Getters;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Gabriels.CRM.DataAccessLayerContracts.EWS.Getters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EWS
{
    public class EWSContactsBL : BaseBL, IEWSContactsBL
    {

		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IEWSContactsDAL _ewsContactsDAL;
		private readonly IContactsToSyncGetter _contactsToSyncGetter;
		private readonly ICrmContactInfoByContactESInfoGetter _crmContactInfoByContactESInfoGetter;

		public EWSContactsBL(
			IApplicationUserProvider applicationUserProvider,
			IContactsToSyncGetter contactsToSyncGetter)
		{			
			_applicationUserProvider = applicationUserProvider;
			_contactsToSyncGetter = contactsToSyncGetter;
		}

		public EWSContactsBL(
			IApplicationUserProvider applicationUserProvider,
			IEWSContactsDAL ewsContactsDAL,
			IContactsToSyncGetter contactsToSyncGetter)
		{
			_applicationUserProvider = applicationUserProvider;
			_ewsContactsDAL = ewsContactsDAL;
			_contactsToSyncGetter = contactsToSyncGetter;
		}
		public EWSContactsBL(
			IEWSContactsDAL ewsContactsDAL,
			IApplicationUserProvider applicationUserProvider,
			IContactsToSyncGetter contactsToSyncGetter,
			ICrmContactInfoByContactESInfoGetter crmContactInfoByContactESInfoGetter)
		{
			_ewsContactsDAL = ewsContactsDAL;
			_applicationUserProvider = applicationUserProvider;
			_contactsToSyncGetter = contactsToSyncGetter;
			_crmContactInfoByContactESInfoGetter = crmContactInfoByContactESInfoGetter;
		}

		public async Task<bool> ShouldSyncXcelerateToExchange(DateTime? startDateModified, DateTime endDateModidified)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _contactsToSyncGetter.ShouldSyncXcelerateToExchange(user.CurrentContext.AccountHierarchy, user.CurrentContext.IdAgent, startDateModified, endDateModidified);			
		}

		public async Task<IEnumerable<CrmContact>> GetCrmContactsAsync(int syncProviderType)
        {
			var user = _applicationUserProvider.GetApplicationUser();

			var deletedContactsResult = await _ewsContactsDAL.GetDeletedCrmContactsAsync(user.CurrentContext.IdAppUserContext, syncProviderType);
			deletedContactsResult = deletedContactsResult.Any() ? deletedContactsResult.ToList() : new List<CrmContactInfo>();
			
			var activeContacts = await _contactsToSyncGetter.GetAsync(user.CurrentContext.AccountHierarchy, user.CurrentContext.IdAgent);			
			var activeContactsResults = activeContacts.ToList().ConvertAll(item =>  _crmContactInfoByContactESInfoGetter.GetRecordAsync(item, syncProviderType));
			
			var result = deletedContactsResult.Any() ?
				deletedContactsResult.Concat<CrmContactInfo>(activeContactsResults)
				: activeContactsResults;

			return Mapper.Map<IEnumerable<CrmContact>>(result);
			
        }
		public async Task<bool> UpdateContactExternalSyncIdAsync(int idContact, string externalSyncId, int syncProviderType)
        {
			var user = _applicationUserProvider.GetApplicationUser();
			return await _ewsContactsDAL.UpdateContactExternalSyncIdAsync(user.Token, idContact, externalSyncId, syncProviderType);
			
		}

		public async Task<bool> UpdateContactAsync(int idContact,
									DateTime? dateModified,
									int syncProviderType,
									string name = null,
									string email = null,
									string phone = null)
        {
			var user = _applicationUserProvider.GetApplicationUser();
			return await _ewsContactsDAL.UpdateContactAsync(user.CurrentContext.IdAppUserContext, idContact, dateModified, syncProviderType, name, email, phone);
		}

		public async Task<int> AddContactAsync(string name,
									string email,
									string phone,
									string externalSyncId,
									DateTime dateModified,
									int syncProviderType)
        {
			var user = _applicationUserProvider.GetApplicationUser();
			return await _ewsContactsDAL.AddContactAsync(user.IdAppUser, name, email, phone, externalSyncId, dateModified, syncProviderType);
        }

		public async Task<bool> DeleteContactAsync(int idContact, DateTime? dateModified, int syncProviderType)
        {
			var user = _applicationUserProvider.GetApplicationUser();
			return await _ewsContactsDAL.DeleteContactAsync(user.CurrentContext.IdAppUserContext, idContact, dateModified, syncProviderType);
		}

	}
}
