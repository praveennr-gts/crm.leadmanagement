using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Authorize(new[] {PermissionKey.AddEditContact})]
	public class ContactSyncBulkHandlerBL : BaseBL, IContactSyncBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IContactSyncApi _contactSyncApi;

		public ContactSyncBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL,
			IContactSyncApi contactSyncApi)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_contactSyncApi = contactSyncApi;
		}

		/// <inheritdoc />
		public async Task<bool> BulkSyncWithResource(IEnumerable<IntValue> idContacts)
		{
			if (idContacts == null)
			{
				return true;
			}

			var idContactsList = idContacts.ToList();
			if (!idContactsList.Any())
			{
				return true;
			}

			var user = _applicationUserProvider.GetApplicationUser();
			var createBulkContactsList = new List<SyncContact>();
			var updateBulkContactsList = new List<SyncContact>();
			foreach (var idContact in idContactsList)
			{
				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact.Value, user.IdAppUser);

				var contact = Mapper.Map<Contact>(contactInfo);
				var syncContact = Mapper.Map<SyncContact>(contact);
				syncContact.Id = contactInfo.IdContact;

				if (string.IsNullOrEmpty(contact.ExternalSyncInfo.ReSource))
				{
					createBulkContactsList.Add(syncContact);
				}
				else
				{
					updateBulkContactsList.Add(syncContact);
				}
			}

			var contactBulkSyncList = new List<ContactBulkSync>();

			//try create bulk api 
			if (createBulkContactsList.Any())
			{
				try
				{
					var responsesList = _contactSyncApi.CreateContactsWithList(createBulkContactsList);

					contactBulkSyncList.AddRange(responsesList.Where(
							response => response.Successful == true && response.Id.HasValue &&
										response.SyncedContactId.HasValue)
						.Select(response => new ContactBulkSync
						{
							IdContact = response.Id.Value,
							ExternalSyncId = response.SyncedContactId.Value.ToString(),
							SyncProviderType = 4
						}));

					for (var index = 0; index < responsesList.Count; index++)
					{
						var response = responsesList[index];
						if (response.Successful != true || !response.Id.HasValue ||
							!response.SyncedContactId.HasValue)
						{
							var syncContact = createBulkContactsList[index];
							ExceptionLogger.LogException(new CRMException(
								$"reSource Integration - Contacts Sync - Create Contacts With List -  IdContact {syncContact.Id} - Response.Message {response.Message}"));
						}
					}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(
						new CRMException("reSource Integration - Contacts Sync - Create Contacts With List", ex));
				}
			}

			//try update bulk api
			if (updateBulkContactsList.Any())
			{
				try
				{
					var responsesList = _contactSyncApi.UpdateContactsWithList(
						updateBulkContactsList.Select(contact => contact.SyncedContactId.ToString()).ToList(),
						updateBulkContactsList);

					contactBulkSyncList.AddRange(responsesList.Where(
							response => response.Successful == true && response.Id.HasValue &&
										response.SyncedContactId.HasValue)
						.Select(response => new ContactBulkSync
						{
							IdContact = response.Id.Value,
							ExternalSyncId = response.SyncedContactId.Value.ToString(),
							SyncProviderType = 4
						}));

					for (var index = 0; index < responsesList.Count; index++)
					{
						var response = responsesList[index];
						if (response.Successful != true || !response.Id.HasValue ||
							!response.SyncedContactId.HasValue)
						{
							var syncContact = createBulkContactsList[index];
							ExceptionLogger.LogException(new CRMException(
								$"reSource Integration - Contacts Sync - Update Contacts With List -  IdContact {syncContact.Id} - Response.Message {response.Message}"));
						}
					}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(
						new CRMException("reSource Integration - Contacts Sync - Update Contacts With List", ex));
				}
			}

			//update bulk db
			try
			{
				var contactBulkSyncInfo = Mapper.Map<IEnumerable<ContactBulkSyncInfo>>(contactBulkSyncList);
				await _contactsDAL.BulkUpdateContactExternalSyncIdAsync(contactBulkSyncInfo);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException("reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId", ex));
				throw;
			}

			//update bulk es
			//try
			//{
			//	var contactBulkSyncInfo = Mapper.Map<IEnumerable<ContactBulkSyncInfo>>(contactBulkSyncList);
			//	await _contactsDAL.BulkUpdateContactExternalSyncIdAsync(contactBulkSyncInfo);
			//}
			//catch (Exception ex)
			//{
			//	ExceptionLogger.LogException(
			//		new CRMException("reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId", ex));
			//	throw;
			//}

			return true;
		}
	}
}