using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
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
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;
		private readonly IContactESInfoByContactInfoGetter _contactESInfoByContactInfoGetter;

		public ContactSyncBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL,
			IContactSyncApi contactSyncApi, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_contactSyncApi = contactSyncApi;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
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
			
			var syncWasSuccessful = true;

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
					syncWasSuccessful = false;
				}
			}

			//try update bulk api
			if (updateBulkContactsList.Any())
			{
				try
				{
					var responsesList = _contactSyncApi.UpdateContactsWithList(
						updateBulkContactsList.Select(contact => contact.SyncedContactId).ToList(),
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
					syncWasSuccessful = false;
				}
			}

			IEnumerable<ContactBulkSyncInfo> contactBulkSyncInfo = new List<ContactBulkSyncInfo>();
			//update bulk db
			try
			{
				contactBulkSyncInfo = Mapper.Map<IEnumerable<ContactBulkSyncInfo>>(contactBulkSyncList);
				await _contactsDAL.BulkUpdateContactExternalSyncIdAsync(contactBulkSyncInfo);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException("reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId", ex));
				throw;
			}

			//update bulk es
			try
			{
				foreach (var contactSyncInfo in contactBulkSyncInfo)
				{
					if (_elasticSearchConfigurationProvider.Enabled && !string.IsNullOrWhiteSpace(contactSyncInfo.ExternalSyncId) &&
						contactSyncInfo.IdContact > 0)
					{
						var dbContactInfo = await _contactsDAL.GetContactByIdContactAsync(contactSyncInfo.IdContact, user.IdAppUser);

						var email = dbContactInfo.Emails.FirstOrDefault() != null
							? dbContactInfo.Emails.First().Email
							: string.Empty;

						// create filter fields dictionary to check for duplicate contacts by name and email, use JsonProperty name and for nested fields use the full path
						var fields = new Dictionary<string, object>
						{
							{"emails.email", email},
							{"firstName", dbContactInfo.FirstName},
							{"lastName", dbContactInfo.LastName}
						};

						// get duplicated contacts
						var duplicatedContacts = await _contactsDAL.SearchContactsByFields(user.AccountHierarchy,
							dbContactInfo.IdAgent, string.IsNullOrEmpty(user.IdAgent), fields, 0, 1, "dateCreated",
							false);

						if (duplicatedContacts != null)
						{
							if (duplicatedContacts.Item2 == 0 || (duplicatedContacts.Item2 == 1 &&
								duplicatedContacts.Item1.First().Id == contactSyncInfo.IdContact))
							{
								var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(dbContactInfo);
								await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
							}
							else
							{
								ExceptionLogger.LogException(new CRMException(
										$"reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId - Duplicated Contact: {dbContactInfo.FirstName} {dbContactInfo.LastName} / {email}"));
								syncWasSuccessful = false;
							}
						}
						else
						{
							ExceptionLogger.LogException(new CRMException(
								"reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId - Error Checking for Duplicated Contacts"));
							syncWasSuccessful = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException("reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId", ex));
				throw;
			}

			return syncWasSuccessful;
		}
	}
}