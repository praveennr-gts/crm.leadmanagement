using Castle.DynamicProxy.Generators;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.EWS
{
    public class EWSContactsBL : BaseBL, IEWSContactsBL
    {
		// private readonly IEWSContactsDAL _ewsContactsDAL; 
		// do we need it or we can use _contactsDAL? most of the methods like delete we can call from _contactsDAL..
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IContactsDAL _contactsDAL;
		private readonly ITimeZoneBL _timeZoneBL;

		public EWSContactsBL(
			IContactsDAL contactsDAL, 
			IApplicationUserProvider applicationUserProvider, 
			ITimeZoneBL timeZoneBL)
		{
			_contactsDAL = contactsDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<bool> ShouldSyncXcelerateToExchange(DateTime? startDateModified, DateTime endDateModidified)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _contactsDAL.ShouldSyncXcelerateToExchange(user.AccountHierarchy, user.IdAgent, startDateModified, endDateModidified);			
		}

		public async Task DeleteByIdAsync(int idContact)
        {
			var user = _applicationUserProvider.GetApplicationUser();
			await _contactsDAL.DeleteByIdAsync(user.IdAgent, idContact, false);
		}

		public async Task CreateContactAsync (int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			// we can set up the contact entity and call _contactsDAL.CreateContactAsync ?
			var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, user.CurrentContext.IdAppUserContext);
			var result =  await _contactsDAL.CreateContactAsync(contactInfo, user.Website.IdWebsite, user.IdAppUser, user.IdAccountGroup, user.IdAccount, user.IdAgent);
			// how do we check the result, what if there is an error? the duplicate and validation is not part of the exchange - can we use this method all together?
			// or we need to implement _contactsDAL.CreateEWSContactAsync where we will not check duplicates?

		}

		public async Task<IEnumerable<Contact>> GetContactsAsync()
        {
			// how can I get all contacts for user (say for the first time it could be 15K for ex...)
			// usp_Utility_ProcessExchangeContact - I don't see the change on parameters @IdAppUserContext is not passed 
			// from code, but expected by procedure
			
			return new List<Contact>();
        }
		
	}
}
