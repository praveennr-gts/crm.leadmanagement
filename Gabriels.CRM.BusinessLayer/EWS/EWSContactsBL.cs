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
		// private readonly IEWSContactsDAL _ewsContactsDAL; 
		// do we need it or we can use _contactsDAL? most of the methods like delete we can call from _contactsDAL..
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IEWSContactsDAL _ewsContactsDAL;
		private readonly IContactsDAL _contactsDAL;
		private readonly IContactsToSyncGetter _contactsToSyncGetter;
		private readonly ICrmContactInfoByContactESInfoGetter _crmContactInfoByContactESInfoGetter;

		public EWSContactsBL(
			IEWSContactsDAL ewsContactsDAL,
			IContactsDAL contactsDAL,
			IApplicationUserProvider applicationUserProvider,
			IContactsToSyncGetter contactsToSyncGetter,
			ICrmContactInfoByContactESInfoGetter crmContactInfoByContactESInfoGetter)
		{
			_ewsContactsDAL = ewsContactsDAL;
			_contactsDAL = contactsDAL;
			_applicationUserProvider = applicationUserProvider;
			_contactsToSyncGetter = contactsToSyncGetter;
			_crmContactInfoByContactESInfoGetter = crmContactInfoByContactESInfoGetter;
		}

		public async Task<bool> ShouldSyncXcelerateToExchange(DateTime? startDateModified, DateTime endDateModidified)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _ewsContactsDAL.ShouldSyncXcelerateToExchange(user.AccountHierarchy, user.IdAgent, startDateModified, endDateModidified);			
		}

		public async Task<IEnumerable<CrmContact>> GetCrmContactsAsync(int syncProviderType)
        {
			var user = _applicationUserProvider.GetApplicationUser();

			var deletedContactsResult = await _ewsContactsDAL.GetDeletedCrmContactsAsync(user.CurrentContext.IdAppUserContext, syncProviderType);
			deletedContactsResult = deletedContactsResult.Any() ? deletedContactsResult.ToList() : new List<CrmContactInfo>();
			
			var activeContacts = await _contactsToSyncGetter.GetAsync(user.AccountHierarchy, user.IdAgent);			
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
			return await _ewsContactsDAL.AddContactAsync(user.IdAgent, user.IdAccount, user.IdAccountGroup, user.IdAppUser, name, email, phone, externalSyncId, dateModified, syncProviderType);
        }

		public async Task<bool> DeleteContactAsync(int idContact, DateTime? dateModified, int syncProviderType)
        {
			var user = _applicationUserProvider.GetApplicationUser();
			// we can actuall delete from eS - but we need to consider keeping the contact in ES and updating its active property
			return await _ewsContactsDAL.DeleteContactAsync(user.CurrentContext.IdAppUserContext, idContact, dateModified, syncProviderType);
		}

	}
}
