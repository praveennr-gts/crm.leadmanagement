using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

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
		private readonly IAccountBL _accountBL;

		public ContactSyncBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL,
			IContactSyncApi contactSyncApi, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter, IAccountBL accountBL)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_contactSyncApi = contactSyncApi;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
			_accountBL = accountBL;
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

			var syncErrorMessage = string.Empty;

			var user = _applicationUserProvider.GetApplicationUser();
			var createBulkContactsList = new List<SyncContact>();
			var updateBulkContactsList = new List<SyncContact>();
			foreach (var idContact in idContactsList)
			{
				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact.Value,
					user.CurrentContext?.IdAppUserContext);

				var contact = Mapper.Map<Contact>(contactInfo);
				var syncContact = Mapper.Map<SyncContact>(contact);
				syncContact.Id = contactInfo.IdContact;
				syncContact.AgentEmail = (await _accountBL.GetAgentEmailByIdAgentAsync(contact.IdAgent));
				syncContact.Notes = !string.IsNullOrWhiteSpace(syncContact.Notes)
					? syncContact.Notes
					: string.Join("<br />\r\n",
						(await _contactsDAL.GetContactNotesAsync(syncContact.Id, user.IdAppUser)).Item1
						?.Select(i => i.Note).ToList() ?? new List<string>());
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
					var responsesList = await _contactSyncApi.CreateContactsWithListAsync(createBulkContactsList);

					contactBulkSyncList.AddRange(responsesList.Where(
							response => response.Successful == true && response.Id.HasValue &&
										response.SyncedContactId.HasValue)
						.Select(response => new ContactBulkSync
						{
							IdContact = response.Id.Value,
							ExternalSyncId = response.SyncedContactId.Value.ToString(),
							SyncProviderType = (int)SyncProviderType.ReSource
						}));

					for (var index = 0; index < responsesList.Count; index++)
					{
						var response = responsesList[index];
						if (response.Successful != true || !response.Id.HasValue ||
							!response.SyncedContactId.HasValue)
						{
							var syncContact = createBulkContactsList[index];
							var newError = $"Error adding contacts for {syncContact.Id} - {syncContact.Email} with message: \"{response.Message}\"";
							var exceptionErrorMessage = $"reSource Integration - Create Contacts With List - {newError}";
							ExceptionLogger.LogException(new CRMException(exceptionErrorMessage));
							syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
								? $"{newError}"
								: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
						}
					}
				}
				catch (Exception ex)
				{
					var newError = $"Error adding contacts with message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Create Contacts With List - {newError}"; 
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
						? $"{newError}"
						: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
				}
			}

			//try update bulk api
			if (updateBulkContactsList.Any())
			{
				try
				{
					var responsesList =  await _contactSyncApi.UpdateContactsWithListAsync(updateBulkContactsList);

					contactBulkSyncList.AddRange(responsesList.Where(
							response => response.Successful == true && response.Id.HasValue &&
										response.SyncedContactId.HasValue)
						.Select(response => new ContactBulkSync
						{
							IdContact = response.Id.Value,
							ExternalSyncId = response.SyncedContactId.Value.ToString(),
							SyncProviderType = (int)SyncProviderType.ReSource
						}));

					for (var index = 0; index < responsesList.Count; index++)
					{
						var response = responsesList[index];
						if (response.Successful != true || !response.Id.HasValue ||
							!response.SyncedContactId.HasValue)
						{
							var syncContact = createBulkContactsList[index];
							var newError = $"Error updating contacts for {syncContact.Id} - {syncContact.Email} with message: \"{response.Message}\"";
							var exceptionErrorMessage = $"reSource Integration - Update Contacts With List - {newError}";
							ExceptionLogger.LogException(new CRMException(exceptionErrorMessage));
							syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
								? $"{newError}"
								: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
						}
					}
				}
				catch (Exception ex)
				{
					var newError = $"Error updating contacts with message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Update Contacts With List - {newError}";
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
						? $"{newError}"
						: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
				}
			}

			IEnumerable<ContactBulkSyncInfo> contactBulkSyncInfo = new List<ContactBulkSyncInfo>();
			//update bulk db
			var exceptionUpdatingBulk = "reSource Integration - Contacts Sync - Bulk Update Contact ExternalSyncId";
			try
			{
				contactBulkSyncInfo = Mapper.Map<IEnumerable<ContactBulkSyncInfo>>(contactBulkSyncList);
				await _contactsDAL.BulkUpdateContactExternalSyncIdAsync(contactBulkSyncInfo);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(exceptionUpdatingBulk, ex));
				throw;
			}

			//update bulk es
			try
			{
				foreach (var contactSyncInfo in contactBulkSyncInfo)
				{
					if (!_elasticSearchConfigurationProvider.Enabled || contactSyncInfo.IdContact < 1 ||
						string.IsNullOrWhiteSpace(contactSyncInfo.ExternalSyncId))
					{
						continue;
					}

					var contactESInfo = new ContactESInfo
					{ 
						Id = contactSyncInfo.IdContact,
						ExternalSyncInfo = new ExternalSyncESInfo
						{
							ReSource = contactSyncInfo.ExternalSyncId
						}
					};
					await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(exceptionUpdatingBulk, ex));
				throw;
			}


			if (!string.IsNullOrEmpty(syncErrorMessage))
			{
				throw new Exception(syncErrorMessage);
			}

			return true;
		}
	}
}