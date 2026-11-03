using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Processors;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.Common.Entities.Configuration;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class ContactsBL : BaseBL, IContactsBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingsDAL _listingsDAL;
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IContactESInfoByContactInfoGetter _contactESInfoByContactInfoGetter;
		private readonly IContactValidatorBL _contactValidatorBL;
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IAgentFollowUpContactsGetter _agentFollowUpContactsGetter;
		private readonly IClearingCenterManagerFollowUpContactsGetter _clearingCenterManagerFollowUpContactsGetter;
		private readonly IClearingCenterConsultantFollowUpContactsGetter _clearingCenterConsultantFollowUpContactsGetter;
		private readonly ICityRealtyManagerFollowUpContactsGetter _cityRealtyManagerFollowUpContactsGetter;
		private readonly ICityRealtyConsultantFollowUpContactsGetter _cityRealtyConsultantFollowUpContactsGetter;
		private readonly IContactSyncApi _contactSyncApi;
		private readonly IAccountBL _accountBL;
		private readonly IContactPhoneProcessor _contactPhoneProcessor;
		private readonly ICompanyLeadFlagProvider _companyLeadFlagProvider;
		private readonly IContactCollectionCityRealtyClearingCenterConsultantProcessor _contactCollectionCityRealtyClearingCenterConsultantProcessor;

		public ContactsBL(IContactsDAL contactsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_contactsDAL = contactsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL,
			IApplicationUserProvider applicationUserProvider, IAuthorizationManager authorizationManager,
			IConfigurationBL configurationBL, IAgentFollowUpContactsGetter agentFollowUpContactsGetter,
			IClearingCenterManagerFollowUpContactsGetter clearingCenterManagerFollowUpContactsGetter,
			IClearingCenterConsultantFollowUpContactsGetter clearingCenterConsultantFollowUpContactsGetter,
			ICityRealtyManagerFollowUpContactsGetter cityRealtyManagerFollowUpContactsGetter,
			ICityRealtyConsultantFollowUpContactsGetter cityRealtyConsultantFollowUpContactsGetter)
		{
			_contactsDAL = contactsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
			_authorizationManager = authorizationManager;
			_configurationBL = configurationBL;
			_agentFollowUpContactsGetter = agentFollowUpContactsGetter;
			_clearingCenterManagerFollowUpContactsGetter = clearingCenterManagerFollowUpContactsGetter;
			_clearingCenterConsultantFollowUpContactsGetter = clearingCenterConsultantFollowUpContactsGetter;
			_cityRealtyManagerFollowUpContactsGetter = cityRealtyManagerFollowUpContactsGetter;
			_cityRealtyConsultantFollowUpContactsGetter = cityRealtyConsultantFollowUpContactsGetter;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL,
			IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL, IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL)
		{
			_contactsDAL = contactsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
			_configurationBL = configurationBL;
			_listingsDAL = listingsDAL;
			_dxServiceProxyBL = dxServiceProxyBL;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL,
			IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL,
			IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter)
			: this(contactsDAL, timeZoneBL, applicationUserProvider, configurationBL, listingsDAL,
				dxServiceProxyBL)
		{
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL,
			IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL,
			IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter, IContactValidatorBL contactValidatorBL,
			IAuthorizationManager authorizationManager, IContactSyncApi contactSyncApi, IAccountBL accountBL,
			IContactPhoneProcessor contactPhoneProcessor, ICompanyLeadFlagProvider companyLeadFlagProvider)
			: this(contactsDAL, timeZoneBL, applicationUserProvider, configurationBL, listingsDAL,
				dxServiceProxyBL)
		{
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
			_contactValidatorBL = contactValidatorBL;
			_authorizationManager = authorizationManager;
			_contactSyncApi = contactSyncApi;
			_accountBL = accountBL;
			_contactPhoneProcessor = contactPhoneProcessor;
			_companyLeadFlagProvider = companyLeadFlagProvider;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL,
			IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL,
			IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter, IContactValidatorBL contactValidatorBL,
			IAuthorizationManager authorizationManager, IContactSyncApi contactSyncApi, IAccountBL accountBL,
			IAgentFollowUpContactsGetter agentFollowUpContactsGetter,
			IClearingCenterManagerFollowUpContactsGetter clearingCenterManagerFollowUpContactsGetter,
			IClearingCenterConsultantFollowUpContactsGetter clearingCenterConsultantFollowUpContactsGetter,
			ICityRealtyManagerFollowUpContactsGetter cityRealtyManagerFollowUpContactsGetter,
			ICityRealtyConsultantFollowUpContactsGetter cityRealtyConsultantFollowUpContactsGetter,
			IContactPhoneProcessor contactPhoneProcessor, ICompanyLeadFlagProvider companyLeadFlagProvider,
			IContactCollectionCityRealtyClearingCenterConsultantProcessor contactCollectionCityRealtyClearingCenterConsultantProcessor)
			: this(contactsDAL, timeZoneBL, applicationUserProvider, configurationBL, listingsDAL,
				dxServiceProxyBL)
		{
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
			_contactValidatorBL = contactValidatorBL;
			_authorizationManager = authorizationManager;
			_contactSyncApi = contactSyncApi;
			_accountBL = accountBL;
			_agentFollowUpContactsGetter = agentFollowUpContactsGetter;
			_clearingCenterManagerFollowUpContactsGetter = clearingCenterManagerFollowUpContactsGetter;
			_clearingCenterConsultantFollowUpContactsGetter = clearingCenterConsultantFollowUpContactsGetter;
			_cityRealtyManagerFollowUpContactsGetter = cityRealtyManagerFollowUpContactsGetter;
			_cityRealtyConsultantFollowUpContactsGetter = cityRealtyConsultantFollowUpContactsGetter;
			_contactPhoneProcessor = contactPhoneProcessor;
			_companyLeadFlagProvider = companyLeadFlagProvider;
			_contactCollectionCityRealtyClearingCenterConsultantProcessor = contactCollectionCityRealtyClearingCenterConsultantProcessor;
		}

		public async Task<Contact> GetContactByIdContactAsync(int idContact, bool includeCustomerInfo = false,
			bool isAdminMode = false)
		{
			return await GetContact(async () =>
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact,
					user.CurrentContext?.IdAppUserContext, includeCustomerInfo, isAdminMode);

				return Mapper.Map<Contact>(contactInfo);
			});
		}

		public async Task<IEnumerable<Contact>> GetBulkContactsByIdContactAsync(IList<int> idContacts)
		{
			var idContactsInfo = HelperMethods.ConvertFromIntListToIntValueInfoList(idContacts);
			var deletedContactInfos = await _contactsDAL.GetBulkContactsByIdContactAsync(idContactsInfo);

			return Mapper.Map<IEnumerable<Contact>>(deletedContactInfos);
		}

		public async Task<Contact> GetContactByIdLeadAsync(int idLead)
		{
			return await GetContact(async () =>
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var contactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, user.CurrentContext.IdAppUserContext);

				return Mapper.Map<Contact>(contactInfo);
			});
		}

		public async Task<int> UpdateContactExternalSyncId(int idContact, string externalSyncId, int syncProviderType)
		{
			return await _contactsDAL.UpdateContactExternalSyncId(idContact, externalSyncId, syncProviderType);
		}

		public async Task<int> DeleteContactExternalSyncId(int idContact, int syncProviderType, string externalSyncId = null)
		{
			return await _contactsDAL.DeleteContactExternalSyncId(idContact, syncProviderType, externalSyncId);
		}

		public async Task<int> BulkDeleteContactsExternalSyncId(List<int> idContacts, int syncProviderType,
			string externalSyncId = null)
		{
			var idContactsInfo = HelperMethods.ConvertFromIntListToIntValueInfoList(idContacts);
			return await _contactsDAL.BulkDeleteContactsExternalSyncId(idContactsInfo, syncProviderType,
				externalSyncId);
		}

		public async Task<ContactResult> CreateContactAsync(Contact contact, bool syncWithReSource = false)
		{
			var validationResults = await _contactValidatorBL.ValidateContactAsync(contact);
			var invalidValues = validationResults.Where(r => !r.IsValid).ToList();
			if (invalidValues.Count > 0)
			{
				return new ContactResult
				{
					Message = string.Join(", ", invalidValues.Select(
						er => string.Join(", ", er.Errors.Select(e => e.ErrorMessage))))
				};
			}

			if (_contactPhoneProcessor.HasContactDuplicatedPhoneNumbers(contact))
			{
				return new ContactResult
				{
					IdContact = -1,
					IsDuplicate = true,
					Message = "Duplicated Phone Number"
				};
			}

			var user = _applicationUserProvider.GetApplicationUser();
			var idAgent = user.RecordType == RecordType.Agent && string.IsNullOrEmpty(contact.IdAgent)
				? user.CurrentContext.IdAgent
				: contact.IdAgent;

			if (idAgent == "0")
			{
				idAgent = null;
			}

			contact.SecondaryOwners = contact.SecondaryOwners?.ToList() ?? new List<SecondaryOwner>();

			if (contact.SecondaryOwners.FirstOrDefault(item => item.IdAppUser == user.IdAppUser) != null
				&& string.Equals(idAgent, user.CurrentContext.IdAgent, StringComparison.CurrentCultureIgnoreCase))
			{
				idAgent = null;
			}

			var hasCityRealtyManager = contact.SecondaryOwners.Any(s =>
				s.IdAgent == null && s.AssignmentType == SecondaryOwnerAssignmentType.CityRealty);
			var hasClearingCenterManager = contact.SecondaryOwners.Any(s =>
				s.IdAgent == null && s.AssignmentType == SecondaryOwnerAssignmentType.ClearingCenter);

			if ((_authorizationManager.UserHasCityRealtyManagerBehaviour && !hasCityRealtyManager)
				|| (_authorizationManager.UserHasClearingCenterManagerBehaviour && !hasClearingCenterManager))
			{
				((List<SecondaryOwner>)contact.SecondaryOwners).Add(new SecondaryOwner
				{
					IdAppUser = user.IdAppUser,
					IdAccount = user.CurrentContext.IdAccount,
					IdAccountGroup = user.CurrentContext.IdAccountGroup,
					AccountHierarchy = user.CurrentContext.AccountHierarchy,
					AssignmentType =
						_authorizationManager.IsUserAuthorized(PermissionKey.HasClearingCenterManagerBehavior)
							? SecondaryOwnerAssignmentType.ClearingCenter
							: SecondaryOwnerAssignmentType.CityRealty
				});
			}

			if (contact.SecondaryOwners.Any() && _configurationBL.IsConfigurationFeatureEnabled(ConfigurationFeature
					.EnableCityRealtyConsultantDisplayOnContactManager))
			{
				await _contactCollectionCityRealtyClearingCenterConsultantProcessor.ProcessAsync(contact);
			}

			contact.Birthday = _timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes).ToString();
			contact.Anniversary = _timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes).ToString();
			contact.PurchaseDate = _timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes).ToString();
			contact.DateCreated = contact.LastActive = _timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString(CultureInfo.CurrentCulture)),
				user.UTCOffsetMinutes).ToString();


			await ProcessCityRegionId(contact);

			if (contact.Emails == null || contact.Emails.Count == 0 ||
				(contact.Emails.Count == 1 && string.IsNullOrEmpty(contact.Emails[0].Email)))
			{
				var emailList = new List<ContactEmail>
				{
					new ContactEmail {Action = "add", Email = string.Empty, Primary = true}
				};

				contact.Emails = emailList;
			}

			SetCompanyLeadFlag(contact);

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			var contactResultInfo = await _contactsDAL.CreateContactAsync(contactInfo, user.Website.IdWebsite,
				user.CurrentContext.IdAppUserContext, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount, idAgent);

			var syncErrorMessage = string.Empty;
			if (contactResultInfo.IdContact > 0 && !contactResultInfo.IsDuplicate && syncWithReSource)
			{
				try
				{
					var syncContact = Mapper.Map<SyncContact>(contact);
					syncContact.Id = contactResultInfo.IdContact;
					syncContact.AgentEmail = (await _accountBL.GetAgentEmailByIdAgentAsync(contact.IdAgent));
					syncContact.Notes = !string.IsNullOrWhiteSpace(syncContact.Notes)
						? syncContact.Notes
						: string.Join("<br />\r\n",
							(await GetContactNotesAsync(syncContact.Id)).Item1?.Select(i => i.Note).ToList() ??
							new List<string>());
					var response = await _contactSyncApi.CreateContactAsync(syncContact);
					if (response.Successful == true && response.SyncedContactId.HasValue)
					{
						var syncedId = response.SyncedContactId.Value.ToString();
						var success = await UpdateContactExternalSyncId(
										  contactResultInfo.IdContact, syncedId, (int)SyncProviderType.ReSource) > 0;
						if (success && contactInfo != null)
						{
							contactInfo.ExternalSyncInfo.ReSource = syncedId;
						}
					}
					else
					{
						var newError =
							$"Error creating contact for {syncContact.Id} - {syncContact.Email} with message: \"{response.Message}\"";
						var exceptionErrorMessage = $"reSource Integration - Create Contact - {newError}";
						ExceptionLogger.LogInfo(new CRMException(exceptionErrorMessage));
						syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
							? $"{newError}"
							: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
					}
				}
				catch (Exception ex)
				{
					var newError =
						$"Error creating contact for {contactResultInfo.IdContact} - {contactResultInfo.Message} with message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Create Contact - {newError}";
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
						? $"{newError}"
						: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
				}
			}

			if (!contactResultInfo.IsDuplicate)
			{
				contactInfo.IdContact = contactResultInfo.IdContact;
				contactInfo.IdLead = contactResultInfo.IdLead;
				contactInfo.IdWebsite = user.Website.IdWebsite;
				contactInfo.IdAgent = idAgent;
				contactInfo.IdAccount = user.CurrentContext.IdAccount;
				contactInfo.IdAccountGroup = user.CurrentContext.IdAccountGroup;
				contactInfo.AccountHierarchy = user.CurrentContext.AccountHierarchy;
				contactInfo.Email = contactInfo.Emails.FirstOrDefault(e => e.Primary) != null
					? contact.Emails.First(e => e.Primary).Email
					: string.Empty;
				contactInfo.DateModified = _timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString(CultureInfo.CurrentCulture)),
				user.UTCOffsetMinutes).GetValueOrDefault();

				var duplicatedContacts = await GetDuplicatedContacts(contactInfo, user.CurrentContext.AccountHierarchy);

				if (duplicatedContacts == null)
				{
					contactResultInfo.Message = "Error Checking for Duplicated Contacts";
					contactResultInfo.IdContact = -1;
				}
				else
				{
					if (duplicatedContacts.Item2 == 0)
					{
						var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);
						await _contactsDAL.IndexAsync(contactESInfo);
					}
					else
					{
						contactResultInfo.IsDuplicate = true;
						contactResultInfo.Message =
							$"Duplicated Contact : {contactInfo.FirstName} {contactInfo.LastName} / {contactInfo.Email}";
						contactResultInfo.IdContact = -1;
					}
				}
			}

			if (contactResultInfo.IdContact > -1 && (!contactInfo.SubscribedToEmails ?? false))
			{
				await _contactsDAL.LogUnsubscribedContact(user.IdAppUser, contactResultInfo.IdContact);
			}

			if (!string.IsNullOrEmpty(syncErrorMessage))
			{
				contactResultInfo.Message = syncErrorMessage;
				contactResultInfo.IdContact = -1;
			}

			return Mapper.Map<ContactResult>(contactResultInfo);
		}

		private void SetCompanyLeadFlag(Contact contact)
		{
			if ((!contact.IsCompanyLead || string.IsNullOrWhiteSpace(contact.Flag) ||
				 contact.Flag.Equals(_companyLeadFlagProvider.Value)) &&
				(_authorizationManager.UserHasClearingCenterManagerBehaviour ||
				 _authorizationManager.UserHasClearingCenterConsultantBehaviour ||
				 _authorizationManager.UserHasCityRealtyManagerBehaviour ||
				 _authorizationManager.UserHasCityRealtyConsultantBehaviour))
			{
				contact.IsCompanyLead = true;
				contact.Flag = _companyLeadFlagProvider.Value;
			}
		}

		public async Task<ContactResult> UpdateContactAsync(Contact contact, bool syncWithReSource = false)
		{
			var validationResults = await _contactValidatorBL.ValidateContactAsync(contact);
			var invalidValues = validationResults.Where(r => !r.IsValid).ToList();
			if (invalidValues.Count > 0)
			{
				return new ContactResult
				{
					Message = string.Join(", ",
						invalidValues.Select(er => string.Join(", ", er.Errors.Select(e => e.ErrorMessage))))
				};
			}

			if (_contactPhoneProcessor.HasContactDuplicatedPhoneNumbers(contact))
			{
				return new ContactResult
				{
					IdContact = -1,
					IsDuplicate = true,
					Message = "Duplicated Phone Number"
				};
			}

			var user = _applicationUserProvider.GetApplicationUser();

			var sqlMinDateValue = System.Data.SqlTypes.SqlDateTime.MinValue.ToString();
			contact.Birthday = string.IsNullOrEmpty(contact.Birthday)
				? sqlMinDateValue
				: _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday),
					user.UTCOffsetMinutes).ToString();
			contact.Anniversary = string.IsNullOrEmpty(contact.Anniversary)
				? sqlMinDateValue
				: _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary),
					user.UTCOffsetMinutes).ToString();
			contact.PurchaseDate = string.IsNullOrEmpty(contact.PurchaseDate)
				? sqlMinDateValue
				: _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate),
					user.UTCOffsetMinutes).ToString();

			contact.LastActive = _timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString(CultureInfo.CurrentCulture)),
				user.UTCOffsetMinutes).ToString();

			if (contact.SecondaryOwners != null && contact.SecondaryOwners.Any() && _configurationBL.IsConfigurationFeatureEnabled(ConfigurationFeature
					.EnableCityRealtyConsultantDisplayOnContactManager))
			{
				await _contactCollectionCityRealtyClearingCenterConsultantProcessor.ProcessAsync(contact);
			}

			await ProcessCityRegionId(contact);

			if (contact.Emails == null || contact.Emails.Count == 0 ||
				contact.Emails.Count == 1 && string.IsNullOrEmpty(contact.Emails[0].Email))
			{
				var emailList = new List<ContactEmail>
				{
					new ContactEmail {Action = "update", Email = string.Empty, Primary = true}
				};

				contact.Emails = emailList;
			}

			SetCompanyLeadFlag(contact);

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			var contactResultInfo = await _contactsDAL.UpdateContactAsync(contactInfo,
				user.Website.IdWebsite, user.CurrentContext.IdAppUserContext);

			var syncErrorMessage = string.Empty;
			if (contactResultInfo.IdContact > 0 && !contactResultInfo.IsDuplicate && syncWithReSource)
			{
				try
				{
					var syncContact = Mapper.Map<SyncContact>(contact);
					syncContact.Id = contactResultInfo.IdContact;
					syncContact.AgentEmail = (await _accountBL.GetAgentEmailByIdAgentAsync(contact.IdAgent));
					syncContact.Notes = !string.IsNullOrWhiteSpace(syncContact.Notes)
						? syncContact.Notes
						: string.Join("<br />\r\n",
							(await GetContactNotesAsync(syncContact.Id)).Item1?.Select(i => i.Note).ToList() ??
							new List<string>());
					var response = await _contactSyncApi.UpdateContactAsync(syncContact.SyncedContactId, syncContact);
					if (response.Successful == true && response.SyncedContactId.HasValue)
					{
						var syncedId = response.SyncedContactId.Value.ToString();
						var success = await UpdateContactExternalSyncId(
										contactResultInfo.IdContact, syncedId, (int)SyncProviderType.ReSource) > 0;
						if (success && contactInfo != null)
						{
							contact.ExternalSyncInfo.ReSource = syncedId;
						}
					}
					else
					{
						var newError = $"Error updating contact for {syncContact.Id} - {syncContact.Email} with message: \"{response.Message}\"";
						var exceptionErrorMessage = $"reSource Integration - Update Contact - {newError}";
						ExceptionLogger.LogInfo(new CRMException(exceptionErrorMessage));
						syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
							? $"{newError}"
							: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
					}
				}
				catch (Exception ex)
				{
					var newError = $"Error updating contact for {contactResultInfo.IdContact} - {contactResultInfo.Message} with message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Update Contact - {newError}";
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					syncErrorMessage = string.IsNullOrWhiteSpace(syncErrorMessage)
						? $"{newError}"
						: $"{syncErrorMessage}::{Environment.NewLine}{newError}";
				}
			}
			else if (!syncWithReSource)
			{
				try
				{
					var success = await DeleteContactExternalSyncId(contact.IdContact,
									(int)SyncProviderType.ReSource) > 0;
					if (success)
					{
						contact.ExternalSyncInfo.ReSource = string.Empty;
					}
				}
				catch (Exception ex)
				{
					syncErrorMessage = $"reSource Integration - Contacts Sync - Update Contact - IdContact {contact.IdContact} - Delete Sync Id";
					ExceptionLogger.LogException(new CRMException(syncErrorMessage, ex));
				}
			}

			if (contactResultInfo.IdContact > -1 && (!contact.SubscribedToEmails ?? false))
			{
				await _contactsDAL.LogUnsubscribedContact(user.IdAppUser, contactResultInfo.IdContact);
			}

			if (!contactResultInfo.IsDuplicate && contactResultInfo.IdContact > 0)
			{
				var contactToUpdate = await _contactsDAL.GetContactByIdContactAsync(contact.IdContact,
					user.CurrentContext?.IdAppUserContext);

				contactToUpdate.Email = contact.Emails.FirstOrDefault(e => e.Primary) != null
					? contact.Emails.First(e => e.Primary).Email
					: string.Empty;

				var duplicatedContacts = await GetDuplicatedContacts(contactToUpdate, user.CurrentContext.AccountHierarchy);
				if (duplicatedContacts == null)
				{
					contactResultInfo.Message = "Error Checking for Duplicated Contacts";
					contactResultInfo.IdContact = -1;
				}
				else
				{
					if (duplicatedContacts.Item2 == 0 ||
						(duplicatedContacts.Item2 == 1 && duplicatedContacts.Item1.First().Id == contact.IdContact))
					{
						var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(contactToUpdate);
						await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
					}
					else
					{
						contactResultInfo.IsDuplicate = true;
						contactResultInfo.Message =
							$"Duplicated Contact : {contactToUpdate.FirstName} {contactToUpdate.LastName} / {contactToUpdate.Email}";
						contactResultInfo.IdContact = -1;
					}
				}
			}

			if (!string.IsNullOrEmpty(syncErrorMessage))
			{
				contactResultInfo.Message = syncErrorMessage;
				contactResultInfo.IdContact = -1;
			}

			return Mapper.Map<ContactResult>(contactResultInfo);
		}

		private async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetDuplicatedContacts(ContactInfo contact, string accountHierarchy)
		{
			// create filter fields dictionary to check for duplicate contacts by name and email
			// use JsonProperty name and for nested fields use the full path
			var fields = new Dictionary<string, object>
			{
				{ "emails.email", contact.Email},
				{ "firstName", contact.FirstName},
				{ "lastName", contact.LastName},
				{ "account", accountHierarchy}
			};

			var idAgent = contact.IdAgent;
			var secondaryOwnerIdAppUsers = contact.SecondaryOwners.Select(u => u.IdAppUser);

			return await _contactsDAL.SearchContactsByFields(accountHierarchy, idAgent,
				secondaryOwnerIdAppUsers, fields, 0, 1, "dateCreated", false);
		}

		public async Task<bool> DeleteContactAsync(int idContact, bool isAdminMode = false, bool markAsSpam = false)
		{
			// validate contact
			if (idContact <= 0)
			{
				return false;
			}

			var contact = await GetContactByIdContactAsync(idContact, isAdminMode: isAdminMode);
			if (contact == null)
			{
				return false;
			}

			var user = _applicationUserProvider.GetApplicationUser();

			#region "delete" contact only from Shared Agents when EnableSharing Contacts is true and isAdmin == false

			var userHasClearingCenterOrCityRealtyBehaviour = _authorizationManager.UserHasClearingCenterManagerBehaviour
				|| _authorizationManager.UserHasClearingCenterConsultantBehaviour
				|| _authorizationManager.UserHasCityRealtyManagerBehaviour
				|| _authorizationManager.UserHasCityRealtyConsultantBehaviour;

			// check if the logged-in user is the owner, otherwise don't delete the contact
			if (!userHasClearingCenterOrCityRealtyBehaviour && user.IsAgent && string.Compare(user.CurrentContext.IdAgent, 
					contact.IdAgent, StringComparison.OrdinalIgnoreCase) != 0 && !isAdminMode)
			{
				var sharedIdAppUsers = contact.SharedIdAppUsers;
				if (!sharedIdAppUsers.Any())
				{
					return false;
				}

				//delete IdAppUser from SharedIdAppUsers in the db
				var initialShares = sharedIdAppUsers.Count;
				sharedIdAppUsers.Remove(user.IdAppUser);
				if (initialShares > sharedIdAppUsers.Count &&
					await _contactsDAL.DeleteContactAsync(user.CurrentContext?.IdAppUserContext, idContact, false, markAsSpam) > 0)
				{
					//update SharedIdAppUsers for both db and es
					await UpdateContactSharedAgentAsync(idContact,
						HelperMethods.ConvertFromIntListToIntValueList(sharedIdAppUsers));
					return true;
				}
				else
				{
					return false;
				}
			}

			#endregion "delete" contact only from Shared Agents when EnableSharing Contacts is true

			var isSuccessful = true;

			// delete sync with reSource first, if available
			var syncWithReSource = _configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableReSourceSync);
			if (syncWithReSource)
			{
				// try to delete the sync contact first
				try
				{
					int tempSyncId;
					if (!string.IsNullOrEmpty(contact.ExternalSyncInfo.ReSource) &&
						int.TryParse(contact.ExternalSyncInfo.ReSource, out tempSyncId) &&
						tempSyncId > 0)
					{
						await _contactSyncApi.DeleteContactAsync(tempSyncId,
							(await _accountBL.GetAgentEmailByIdAgentAsync(contact.IdAgent)));
					}
				}
				catch (Exception ex)
				{
					var newError = $"Error deleting contact with id {idContact} and message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Delete Contact - {newError}";
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					isSuccessful = false;
				}

				// if synced contact was deleted, delete our link id to the external synced contact
				if (isSuccessful)
				{
					try
					{
						await _contactsDAL.DeleteContactExternalSyncId(idContact, (int)SyncProviderType.ReSource);
					}
					catch (Exception ex)
					{
						var newError = $"Error deleting external sync for contact with id {idContact} and message: \"{ex.Message}\"";
						var exceptionErrorMessage = $"reSource Integration - Delete External Sync Contact - {newError}";
						ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
						isSuccessful = false;
					}
				}
			}

			// if possible, delete the contact from our db
			isSuccessful = isSuccessful && await _contactsDAL.DeleteContactAsync(user.CurrentContext?.IdAppUserContext, idContact, isAdminMode, markAsSpam) > 0;

			// if elastic search is enabled, delete the contact from ES too
			if (isSuccessful)
			{
				await _contactsDAL.DeleteByIdAsync(user.CurrentContext.IdAgent, idContact, isAdminMode || userHasClearingCenterOrCityRealtyBehaviour);
			}

			// return the status of all the above
			return isSuccessful;
		}

		#region BulkDeleteContactsAsync method & helpers

		public async Task<bool> BulkDeleteContactsAsync(IList<string> idContactsValues, bool markAsSpam = false, bool isAdminMode = false)
		{
			if (idContactsValues == null || !idContactsValues.Any())
			{
				return false;
			}

			var idContacts = HelperMethods.ConvertFromStringListToIntList(idContactsValues);
			if (idContacts == null || !idContacts.Any())
			{
				return false;
			}

			return await BulkDeleteContactsAsync(idContacts, isAdminMode, markAsSpam);
		}

		public async Task<bool> BulkDeleteContactsAsync(IList<int> idContacts, bool isAdminMode = false,
			bool markAsSpam = false)
		{
			#region validate contacts

			if (idContacts == null || !idContacts.Any())
			{
				return false;
			}

			var contacts = (await GetBulkContactsByIdContactAsync(idContacts)).ToList();
			if (!contacts.Any())
			{
				return false;
			}

			#endregion validate contacts

			// check if the logged-in user is the owner, otherwise don't delete the contact
			var userHasClearingCenterOrCityRealtyBehaviour = _authorizationManager.UserHasClearingCenterManagerBehaviour
															 || _authorizationManager
																 .UserHasClearingCenterConsultantBehaviour
															 || _authorizationManager.UserHasCityRealtyManagerBehaviour
															 || _authorizationManager
																 .UserHasCityRealtyConsultantBehaviour;
			var isAdminOrHasCustomBehaviour = isAdminMode || userHasClearingCenterOrCityRealtyBehaviour;

			var user = _applicationUserProvider.GetApplicationUser();

			// delete contact when shared contact with agents
			// only from Shared Agents when EnableSharing Contacts is true and isAdmin == false
			if (user.IsAgent && !isAdminOrHasCustomBehaviour)
			{
				var unsharedContacts = await DeleteSharedContactsAsync(contacts, markAsSpam);
				if (unsharedContacts.Any())
				{
					contacts = unsharedContacts;
				}
				else
				{
					return true;
				}
			}

			var isSuccessful = await TryDeleteContactsExternalSynced(contacts,
				_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableReSourceSync));

			// if possible, delete the contact from our db
			if (isSuccessful)
			{
				isSuccessful = await BulkDeleteContactsAsync(contacts, user, isAdminMode, markAsSpam);

				// if elastic search is enabled, delete the contact from ES too
				if (isSuccessful)
				{
					await _contactsDAL.BulkDeleteByIdAsync(user.CurrentContext.IdAgent, contacts.Select(i => i.IdContact).ToList(),
						isAdminOrHasCustomBehaviour);
				}
			}

			// return the status of all the above
			return isSuccessful;
		}

		public async Task<List<Contact>> DeleteSharedContactsAsync(IList<Contact> contacts, bool isAdminMode = false,
			bool markAsSpam = false)
		{
			if (contacts == null || !contacts.Any())
			{
				return new List<Contact>();
			}

			var user = _applicationUserProvider.GetApplicationUser();
			var unsharedContacts = new List<Contact>();

			foreach (var contact in contacts)
			{
				if (string.Compare(user.CurrentContext.IdAgent, contact.IdAgent, StringComparison.OrdinalIgnoreCase) == 0)
				{
					unsharedContacts.Add(contact);
					continue;
				}

				var sharedIdAppUsers = contact.SharedIdAppUsers;
				if (sharedIdAppUsers.Any())
				{
					//delete IdAppUser from SharedIdAppUsers in the db
					var initialShares = sharedIdAppUsers.Count;
					sharedIdAppUsers.Remove(user.IdAppUser);

					if (initialShares > sharedIdAppUsers.Count && await _contactsDAL.DeleteContactAsync(
						user.CurrentContext?.IdAppUserContext, contact.IdContact, isAdminMode, markAsSpam) > 0)
					{
						//update SharedIdAppUsers for both db and es
						await UpdateContactSharedAgentAsync(contact.IdContact,
							HelperMethods.ConvertFromIntListToIntValueList(sharedIdAppUsers));
					}
					else
					{
						unsharedContacts.Add(contact);
					}
				}
				else
				{
					unsharedContacts.Add(contact);
				}
			}

			return unsharedContacts;
		}

		private async Task<bool> TryDeleteContactsExternalSynced(IList<Contact> contacts,
			bool isEnableReSourceSyncEnabled = false)
		{
			// delete sync with reSource first, if available
			if (!isEnableReSourceSyncEnabled)
			{
				return true;
			}

			var isSuccessful = true;

			var agentsEmails = await GetAgentsEmailsForContactsAsync(contacts);

			var successfulUnSyncedIds = new List<int>();
			foreach (var contact in contacts)
			{
				// try to delete the sync contact first
				try
				{
					int tempSyncId;
					if (!string.IsNullOrEmpty(contact.ExternalSyncInfo.ReSource) &&
						int.TryParse(contact.ExternalSyncInfo.ReSource, out tempSyncId) && tempSyncId > 0)
					{
						await _contactSyncApi.DeleteContactAsync(tempSyncId,
							agentsEmails[contact.IdAgent] ?? string.Empty);
					}
				}
				catch (Exception ex)
				{
					var newError = $"Error deleting contact with id {contact.IdContact} and message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Delete Contact - {newError}";
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					isSuccessful = false;
				}

				successfulUnSyncedIds.Add(contact.IdContact);
			}

			// if synced contact was deleted, delete our link id to the external synced contact
			if (successfulUnSyncedIds.Any() && isSuccessful)
			{
				try
				{
					await BulkDeleteContactsExternalSyncId(successfulUnSyncedIds, (int)SyncProviderType.ReSource);
				}
				catch (Exception ex)
				{
					var newError = $"Error deleting external sync for contacts and message: \"{ex.Message}\"";
					var exceptionErrorMessage = $"reSource Integration - Delete External Sync Contact - {newError}";
					ExceptionLogger.LogException(new CRMException(exceptionErrorMessage, ex));
					isSuccessful = false;
				}
			}

			return isSuccessful;
		}

		private async Task<Dictionary<string, string>> GetAgentsEmailsForContactsAsync(IList<Contact> contacts)
		{
			var idAgents = contacts.Select(i => i.IdAgent).ToList();
			return await _accountBL.GetBulkAgentEmailByIdAgentAsync(idAgents);
		}

		private async Task<bool> BulkDeleteContactsAsync(IList<Contact> contacts, ApplicationUser user,
			bool isAdminMode, bool markAsSpam)
		{
			var idContactsInfo = HelperMethods.ConvertFromIntListToIntValueInfoList(
				contacts.Select(i => i.IdContact).ToList());
			return await _contactsDAL.BulkDeleteContactsAsync(idContactsInfo,
				user.CurrentContext?.IdAppUserContext, isAdminMode, markAsSpam) > 0;
		}

		#endregion BulkDeleteContactsAsync method & helpers

		public async Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactFamilyMembersByIdContactAsync(idContact);
			return Mapper.Map<IEnumerable<ContactFamilyMember>>(result);
		}

		public async Task AddContactNoteAsync(ContactNote contactNote)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			await _contactsDAL.AddContactNoteAsync(user.IdAppUser, Mapper.Map<ContactNoteInfo>(contactNote));

			await UpdateAllContactNotesESAsync(contactNote.IdContact);
		}

		public async Task UpdateContactNoteAsync(ContactNote contactNote)
		{
			await _contactsDAL.UpdateContactNoteAsync(Mapper.Map<ContactNoteInfo>(contactNote));

			await UpdateAllContactNotesESAsync(contactNote.IdContact);
		}

		public async Task DeleteContactNoteAsync(int idContactNote)
		{
			await _contactsDAL.DeleteContactNoteAsync(idContactNote);

			await UpdateAllContactNotesESAsync(idContactNote);
		}

		public async Task<Tuple<IEnumerable<ContactNote>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0,
			int? recordsTo = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _contactsDAL.GetContactNotesAsync(idContact, user.CurrentContext.IdAppUserContext, recordsFrom, recordsTo);

			return new Tuple<IEnumerable<ContactNote>, int>(Mapper.Map<IEnumerable<ContactNote>>(result.Item1), result.Item2);
		}

		public async Task<Tuple<IEnumerable<ContactFollowUp>, int>> SearchFollowUpContactsAsync(
														string status,
														bool followUpToday,
														int recordsFrom = 0,
														int? recordsTo = null,
														string orderBy = "dateassigned",
														bool orderAscending = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var followUpConfiguration = await _configurationBL.GetFollowUpLeadConfigurationInfoAsync();

			var rules = JsonConvert.DeserializeObject<Dictionary<string, string>>(followUpConfiguration.Rules);
			if (rules.ContainsKey(status))
			{
				var inactive = rules[status];
				// Convention - use decimal to set up hours 0.1, 0.12...
				// We will assume we will not mix days and hours - 1.2 or 5. or 4.0 are invalid settings

				DateTime? start;
				DateTime endDate;

				if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableContactFollowUpShowAllContacts))
				{
					start = null;
					endDate = DateTime.Now;
				}
				else if (inactive.Contains(".")) // Hour-based inactivity, e.g. "0.3" means 3 hours
				{
					var inactiveHours = int.Parse(inactive.Split('.')[1]);
					start = followUpToday ? (DateTime?)DateTime.Now.AddHours(-(inactiveHours + 1)) : null;
					endDate = followUpToday ? DateTime.Now.AddHours(-inactiveHours) : DateTime.Now.AddHours(-(inactiveHours + 1));
				}
				else // Day-based inactivity, e.g. "0", "3", "10", "90"
				{
					var inactiveDays = int.Parse(inactive);
					if(inactiveDays == 0)
					{
                        start = followUpToday ? (DateTime?)DateTime.Today : null;
                        endDate = DateTime.Now;
                    }
					else
					{
                        start = followUpToday ? (DateTime?)DateTime.Today.AddDays(-(inactiveDays + 1)) : null;
                        endDate = DateTime.Today.AddDays(-inactiveDays);
                    }
				}                				

				Tuple<IEnumerable<ContactESInfo>, int> contactESInfoTuple;

				if (_authorizationManager.UserHasCityRealtyManagerBehaviour)
				{
					contactESInfoTuple = await _cityRealtyManagerFollowUpContactsGetter.GetAsync(user.CurrentContext.AccountHierarchy, user.IdAppUser, start, endDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending, status);
				}
				else if (_authorizationManager.UserHasCityRealtyConsultantBehaviour)
				{
					contactESInfoTuple = await _cityRealtyConsultantFollowUpContactsGetter.GetAsync(user.CurrentContext.AccountHierarchy, user.IdAppUser, start, endDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending, status);
				}
				else if (_authorizationManager.UserHasClearingCenterManagerBehaviour)
				{
					contactESInfoTuple = await _clearingCenterManagerFollowUpContactsGetter.GetAsync(user.CurrentContext.AccountHierarchy, user.IdAppUser, start, endDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending, status);
				}
				else if (_authorizationManager.UserHasClearingCenterConsultantBehaviour)
				{
					contactESInfoTuple = await _clearingCenterConsultantFollowUpContactsGetter.GetAsync(user.CurrentContext.AccountHierarchy, user.IdAppUser, start, endDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending, status);
				}
				else // default agent
				{
					contactESInfoTuple = await _agentFollowUpContactsGetter.GetAsync(user.CurrentContext.AccountHierarchy, user.CurrentContext.IdAgent?.ToLower(), start, endDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending, status);
				}

				var contactFollowUpInfoCollection = Mapper.Map<IEnumerable<ContactFollowUpInfo>>(contactESInfoTuple.Item1).ToList();

				if (contactFollowUpInfoCollection.Any())
				{
					var lastActivityData = (await _contactsDAL.GetLastActivityInfoByIdContactsAsync(contactFollowUpInfoCollection.Select(item => new IntValueInfo { Value = item.IdContact }))).ToDictionary(item => item.IdContact, item => item);

					if (lastActivityData.Any())
					{
						foreach (var contact in contactFollowUpInfoCollection.Where(c => lastActivityData.ContainsKey(c.IdContact)))
						{
							contact.LastActivity = lastActivityData[contact.IdContact].ActivityDescription;
							contact.Comments = lastActivityData[contact.IdContact].Comments;
							contact.DaysNoAction = lastActivityData[contact.IdContact].DaysNoAction;
						}
					}
				}

				var contacts = Mapper.Map<IEnumerable<ContactFollowUp>>(contactFollowUpInfoCollection);

				return new Tuple<IEnumerable<ContactFollowUp>, int>(contacts, contactESInfoTuple.Item2);
			}

			return null;
		}

		public async Task<IEnumerable<ContactType>> GetContactTypesAsync(int? idWebsite = null)
		{
			var result = await _contactsDAL.GetContactTypesAsync(idWebsite);

			return Mapper.Map<IEnumerable<ContactType>>(result);
		}

		public async Task<IEnumerable<ContactType>> GetContactTypesByIdContactAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactTypesByIdContactAsync(idContact);

			return Mapper.Map<IEnumerable<ContactType>>(result);
		}

		public async Task<IEnumerable<Contact>> GetContactsByParentContactIdAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactsByParentContactIdAsync(idContact);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<ContactPhoneType>> GetContactPhoneTypesAsync()
		{
			var result = await _contactsDAL.GetContactPhoneTypesAsync();

			return Mapper.Map<IEnumerable<ContactPhoneType>>(result);
		}

		public async Task<IEnumerable<ContactRelationshipType>> GetContactRelationshipTypesAsync()
		{
			var result = await _contactsDAL.GetContactRelationshipTypesAsync();

			return Mapper.Map<IEnumerable<ContactRelationshipType>>(result);
		}

		public async Task<IEnumerable<ContactCompany>> GetContactCompaniesBySearchTermAsync(string name, int count)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetContactCompaniesBySearchTermAsync(user.Website.IdWebsite, name, count);

			return Mapper.Map<IEnumerable<ContactCompany>>(result);
		}

		public async Task<IEnumerable<Contact>> GetShowingAgentsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetShowingAgentsAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactType> contactTypes)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.ConvertContactToLeadAsync(idContact, Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes), user.CurrentContext.IdAppUserContext);
		}

		private async Task<Contact> GetContact(Func<Task<Contact>> contactProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var contact = await contactProvider();

			if (contact != null)
			{
				contact.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						contact.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				contact.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						contact.Birthday, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				contact.Anniversary = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						contact.Anniversary, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				contact.PurchaseDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						contact.PurchaseDate, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				contact.LastActive = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						contact.LastActive, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;

				contact.FamilyMembers?.ForEach(familyMember =>
				{
					familyMember.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
												familyMember.Birthday, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				});

				contact.ContactInquiries?.ForEach(contactInquiry =>
				{
					contactInquiry.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
													contactInquiry.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
					if (contactInquiry.RecordType == RecordType.Listing && string.IsNullOrEmpty(contactInquiry.SEOUrl))
					{
						var parts = contactInquiry.IdRecord.Split('-');
						contactInquiry.SEOUrl = parts.Length > 3
							? string.Format("http://{0}/id/{1}-{2}", user.Website.WebsiteUrl, parts[2], parts[3])
							: string.Format("http://{0}/id/{1}", user.Website.WebsiteUrl, contactInquiry.IdRecord);
					}
				});

				contact.SavedSearches?.ForEach(search =>
				{
					search.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											search.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
					if (!string.IsNullOrEmpty(search.SearchLocation))
					{
						var locations = Convert.ToString(search.SearchLocation).Split(';');
						var locationParts = locations.Select(loc =>
								loc.Contains(":") ? loc.Split(':')[0].Replace("^", ", ") : loc.Replace("^", ", "))
							.ToList();
						search.SearchLocation = string.Join(";", locationParts.ToArray());
					}
					else
					{
						search.SearchLocation = string.Empty;
					}

					search.DisplayTitle = (string.IsNullOrEmpty(search.SearchLocation)
						? search.DisplayTitle
						: $"{search.DisplayTitle} - {search.SearchLocation}");
				});

				if (contact.SavedListings != null && contact.SavedListings.Any())
				{
					var listingIds = contact.SavedListings.Select(l => l.IdListing).ToArray();

					var fields = new[] { "addresses.street", "addresses.city", "addresses.stateAbbreviation", "addresses.zip", "price", "features.bedrooms", "features.baths", "account", "meta.idWeb" };
					var listingESInfoList = await _listingsDAL.GetESRecordsByIdsAsync(user.CurrentContext.AccountHierarchy, listingIds, fields, ElasticSearchType.Listings);
					var listingESList = new Tuple<IEnumerable<ListingES>, int>(Mapper.Map<IEnumerable<ListingES>>(listingESInfoList.Item1), listingESInfoList.Item2);

					// CLM-17693 - Exclude listings that are not in ES
					var idsFromES = listingESList.Item1.Select(l => l.IdListing);
					contact.SavedListings = contact.SavedListings.Where(l => idsFromES.Contains(l.IdListing, StringComparer.OrdinalIgnoreCase)).ToList();

					foreach (var listing in listingESList.Item1)
					{
						var savedListing = contact.SavedListings.FirstOrDefault(c => c.IdListing == listing.IdListing && string.IsNullOrEmpty(c.Title));
						if (savedListing != null && string.IsNullOrEmpty(savedListing.Title))
						{
							savedListing.Title = savedListing.DisplayTitle = SetTitleFromListing(listing);
						}
					}
					contact.SavedListings = contact.SavedListings.Where(listing => !string.IsNullOrEmpty(listing.Title)).ToList();

					contact.SavedListings.ForEach(savedListing =>
					{
						savedListing.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
								savedListing.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
					});
				}

				contact.CalendarEvents?.ForEach(calendarEvent =>
				{
					calendarEvent.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
												calendarEvent.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
					calendarEvent.StartDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
												calendarEvent.StartDate, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
					calendarEvent.EndDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
												calendarEvent.EndDate, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				});

				contact.DripMarketingCampaigns?.ForEach(dripCampaign =>
				{
					dripCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
												dripCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				});


				if (contact.LaunchStatuses != null)
				{
					var ix = 0;
					contact.LaunchStatuses.ForEach(launchStatus =>
					{
						launchStatus.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
							launchStatus.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;

						if (string.Equals(launchStatus.Name, "LAUNCH"))
						{
							if (ix < contact.LaunchStatuses.Count - 1)
							{
								launchStatus.Duration = DateTime.Parse(contact.LaunchStatuses[ix + 1].DateCreated)
									.Subtract(DateTime.Parse(contact.LaunchStatuses[ix].DateCreated)).Days;
							}
							else
							{
								launchStatus.Duration = DateTime.Now.Subtract(DateTime.Parse(contact.LaunchStatuses[ix].DateCreated)).Days;
							}
						}
						ix++;
					});
				}

				contact.UploadedProtectedFiles?.ForEach(uploadedProtectedFile =>
				{
					uploadedProtectedFile.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
									uploadedProtectedFile.DateCreated, user.UTCOffsetMinutes), DateTimeFormat) ?? string.Empty;
				});
			}

			return contact;
		}

		private async Task UpdateAllContactNotesESAsync(int idContact)
		{
			var notes = await _contactsDAL.GetAllContactNotesByIdContactAsync(idContact);

			await _contactsDAL.UpdatePartialAsync(idContact, new { notes = notes });
		}

		public async Task<Tuple<IEnumerable<Listing>, int>> GetMatchedListingsAsync(decimal? minPrice,
			decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<ContactLocation> locations,
			IEnumerable<PropertyType> propertyTypes, IEnumerable<Channel> channels, int recordsFrom, int recordsTo)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var filters = new Dictionary<string, object>();

			if (minPrice != null)
			{
				filters.Add("pricemin", minPrice);
			}

			if (maxPrice != null)
			{
				filters.Add("pricemax", maxPrice);
			}

			if (bedrooms != null)
			{
				filters.Add("beds", bedrooms);
			}

			if (bathrooms != null)
			{
				filters.Add("baths", bathrooms);
			}

			if (locations != null)
			{
				var locationsList = locations.ToList();
				if (locationsList.Any())
				{
					var idRegions = new List<decimal>();
					foreach (var location in locationsList.Where(l => !string.IsNullOrEmpty(l.IdRegion)))
					{
						decimal idRegion = 0;
						if (decimal.TryParse(location.IdRegion, out idRegion) && idRegion != 0)
						{
							idRegions.Add(idRegion);
						}
					}
					if (idRegions.Any())
					{
						var regions = (await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(idRegions)).ToArray();
						if (regions.Any())
						{
							var locRegions = _dxServiceProxyBL.GetLocationsSuggestResultFromRenoRegionAsync(regions).ToArray();
							if (locRegions.Any())
							{
								var locationRegions = locRegions.Select(r => r.IdRegionsFull).ToArray();
								filters.Add("location", locationRegions.Any() ? string.Join(";", locationRegions) : "-1");
							}
						}

					}
				}
			}

			if (propertyTypes != null)
			{
				var propertyTypesList = propertyTypes.ToList();
				if (propertyTypesList.Any())
				{
					var propTypes = propertyTypesList.Where(pt => !string.IsNullOrEmpty(pt.Name)).Select(p => p.Name)
						.ToList();
					if (propTypes.Any())
					{
						filters.Add("propertytype", string.Join(";", propTypes));
					}
				}
			}

			var listingTypes = new string[] { };
			if (channels != null)
			{
				listingTypes = channels
					.Where(ch =>
						!string.IsNullOrEmpty(ch.Name) &&
						!ch.Name.Equals("all", StringComparison.InvariantCultureIgnoreCase)).Select(c => c.Name)
					.ToArray();
			}

			if (!listingTypes.Any())
			{
				listingTypes = new[]
				{
					MetaTypeValue.Sales, user.CurrentContext.IdAccountGroup == 526 ||
						user.CurrentContext.IdAccountGroup == 10 ||
                        user.CurrentContext.IdAccountGroup == 170
                        ? MetaTypeValue.VacationRentals
						: MetaTypeValue.Rentals
				};
			}

			filters.Add("channel", string.Join(",", listingTypes));

			var fields = new[]
			{
				"addresses.street", "addresses.city", "addresses.stateAbbreviation", "addresses.zip", "price",
				"features.bedrooms", "features.baths", "account", "meta.idWeb", "meta.type", "agents.id"
			};

			var accountHierarchy = user.WebsiteAccountHierarchy;
			var listingsQueryAccountFilterType = user.ListingsQueryAccountFilterType;
			if (_configurationBL.IsConfigurationFeatureEnabled("enableMatchedListingsFromRegionalClients"))
			{
				accountHierarchy = user.Website.CorpWebsiteAccountHierarchy;
				listingsQueryAccountFilterType = ListingsQueryType.UseAccountHierarchyAndIdClient;
			}

			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(new[] { accountHierarchy },
				_configurationBL.GetIdClientsForListings(), listingsQueryAccountFilterType, filters, fields,
				ElasticSearchType.Listings, recordsFrom, recordsTo - recordsFrom, "IdAgents");

			var listingESList = Mapper.Map<IEnumerable<ListingES>>(listingESInfoList.Item1);

			var listings = listingESList.Select(listingES => new Listing
			{
				IdListing = listingES.IdListing,
				Channel = listingES.Channel,
				IdAgents = !string.IsNullOrEmpty(listingES.IdAgents) ? listingES.IdAgents.Split('^').ToList() : null,
				DisplayTitle = SetTitleFromListing(listingES)
			});

			return new Tuple<IEnumerable<Listing>, int>(listings, listingESInfoList.Item2);
		}

		public async Task<IEnumerable<ContactTag>> GetContactTagsForDripAsync(IEnumerable<StringValue> idAgents = null, bool onBehalfOfMultipleAgents = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result =
				await _contactsDAL.GetContactTagsForDripAsync(user.CurrentContext.IdAppUserContext, Mapper.Map<IEnumerable<StringValueInfo>>(idAgents), onBehalfOfMultipleAgents);

			return Mapper.Map<IEnumerable<ContactTag>>(result);
		}

		public async Task<IEnumerable<ContactTag>> GetCompanySendOnlyContactTagsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetCompanySendOnlyContactTagsAsync(user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<ContactTag>>(result);
		}

		public async Task<ContactTag> CreateContactTagAsync(ContactTag contactTag)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.CreateContactTagAsync(Mapper.Map<ContactTagInfo>(contactTag), user.CurrentContext.IdAppUserContext);

			return Mapper.Map<ContactTag>(result);
		}

		public async Task<ContactTagResult> UpdateContactTagAsync(ContactTag contactTag)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _contactsDAL.UpdateContactTagAsync(Mapper.Map<ContactTagInfo>(contactTag), user.CurrentContext.IdAppUserContext);
			return Mapper.Map<ContactTagResult>(result);
		}

		public async Task RemoveTagsAsync(IEnumerable<IntValue> idTags)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idTagsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idTags)?.ToList();

			var tags = await _contactsDAL.GetTagsByIdsAsync(idTagsInfo);
			var contactTagInfos = tags.ToList();

			if (contactTagInfos.Any())
			{
				await _contactsDAL.DisassociateTagsFromContactsAsync(contactTagInfos.ToList().ConvertAll(item => item.Key));
			}

			await _contactsDAL.RemoveContactTagsAsync(idTagsInfo, user.IdAppUser);
		}

		public async Task RemoveTagFromAllContactsAsync(int idTag)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.RemoveTagFromAllContactsAsync(idTag, user.IdAppUser);
		}

		public async Task TagContactsAsync(IEnumerable<IntValue> idTags, IEnumerable<IntValue> idContacts)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await
				_contactsDAL.TagContactsAsync(Mapper.Map<IEnumerable<IntValueInfo>>(idTags),
					Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), user.CurrentContext.IdAppUserContext);
		}

		public async Task FlagContactsAsync(IEnumerable<StringValue> flags, IEnumerable<IntValue> idContacts)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await
				_contactsDAL.FlagContactsAsync(Mapper.Map<IEnumerable<StringValueInfo>>(flags),
					Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), user.CurrentContext.IdAppUserContext);
		}

		public async Task<IEnumerable<ETeamMember>> GetETeamMembersAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetETeamMembersAsync(user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<ETeamMember>>(result);
		}

		public async Task<IEnumerable<ContactConsultant>> GetGTSConsultantsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetGTSConsultantsAsync(user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<ContactConsultant>>(result);
		}

		private string SetTitleFromListing(ListingES listing)
		{
			var addressParts = new List<string>
			{
				listing.Address,
				listing.AddrCity,
				listing.AddrStateAbbr,
				listing.AddrZip,
			};
			addressParts.RemoveAll(string.IsNullOrEmpty);
			var titleBuilder = new StringBuilder(string.Join(", ", addressParts));

			decimal numericListingPrice;
			if (!string.IsNullOrEmpty(listing.Price) && decimal.TryParse(listing.Price, out numericListingPrice))
			{
				titleBuilder.AppendFormat(" {0}", decimal.Parse(listing.Price).FormatAsPrice(0, currencySymbol: "$"));
			}

			if (!string.IsNullOrEmpty(listing.Bedroom))
			{
				titleBuilder.AppendFormat(" {0} BD ", listing.Bedroom);
			}

			if (!string.IsNullOrEmpty(listing.BathsFull))
			{
				titleBuilder.AppendFormat(" {0} {1} BA", !string.IsNullOrEmpty(listing.Bedroom) ? "/" : "", listing.BathsFull);
			}

			return titleBuilder.ToString();
		}

		/// <summary>
		/// Obsolete?
		/// </summary>
		/// <param name="filterName"></param>
		/// <param name="valueNames"></param>
		/// <param name="filters"></param>
		/// <returns></returns>
		private List<long> GetFilterOptions(string filterName, IEnumerable<string> valueNames,
			Dictionary<string, List<KeyValuePair<string, string>>> filters)
		{
			var result = new List<long>();

			if (filters != null && valueNames != null)
			{
				if (filters.ContainsKey(filterName))
				{
					foreach (var valueName in valueNames)
					{
						var refinement = filters[filterName].FirstOrDefault(kvp =>
							string.Equals(kvp.Key, valueName, StringComparison.InvariantCultureIgnoreCase));
						if (!string.IsNullOrEmpty(refinement.Value))
						{
							result.Add(long.Parse(refinement.Value.Split('|')[0]));
						}
					}
				}
			}

			return result;
		}

		private async Task ProcessCityRegionId(Contact contact)
		{
			if (contact.RenterPreference?.ListingPreferences != null &&
				contact.RenterPreference.ListingPreferences.Any() &&
				contact.RenterPreference.ListingPreferences.FirstOrDefault(
					preference => preference.CityRegionId > 0) != null)
			{
				var cityRegionIds = contact.RenterPreference.ListingPreferences
					.Where(renterPreference => renterPreference.CityRegionId > 0)
					.Select(preference => preference.CityRegionId).ToList();
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(cityRegionIds);
				var renoRegions = regions as RenoRegion[] ?? regions.ToArray();
				if (renoRegions.Any())
				{
					var preferenceLookup = contact.RenterPreference.ListingPreferences.ToLookup(x => x.CityRegionId);
					foreach (var region in renoRegions)
					{
						foreach (var preference in preferenceLookup[region.CityRegionId])
						{
							preference.City = region.City;
							preference.State = region.StateAbbreviation;
							preference.Country = region.CountryAbbreviation;
						}
					}
				}
			}

			if (contact.SellerPreference?.ListingPreferences != null &&
				contact.SellerPreference.ListingPreferences.Any() &&
				contact.SellerPreference.ListingPreferences.FirstOrDefault(
					preference => preference.CityRegionId > 0) != null)
			{
				var cityRegionIds = contact.SellerPreference.ListingPreferences
					.Where(sellerPreference => sellerPreference.CityRegionId > 0)
					.Select(preference => preference.CityRegionId).ToList();
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(cityRegionIds);
				var renoRegions = regions as RenoRegion[] ?? regions.ToArray();
				if (renoRegions.Any())
				{
					var preferenceLookup = contact.SellerPreference.ListingPreferences.ToLookup(x => x.CityRegionId);
					foreach (var region in renoRegions)
					{
						foreach (var preference in preferenceLookup[region.CityRegionId])
						{
							preference.City = region.City;
							preference.State = region.StateAbbreviation;
							preference.Country = region.CountryAbbreviation;
						}
					}
				}
			}

			if (contact.LandlordPreference?.ListingPreferences != null &&
				contact.LandlordPreference.ListingPreferences.Any() &&
				contact.LandlordPreference.ListingPreferences.FirstOrDefault(
					landlordPreference => landlordPreference.CityRegionId > 0) != null)
			{
				var cityRegionIds = contact.LandlordPreference.ListingPreferences
					.Where(landlordPreference => landlordPreference.CityRegionId > 0)
					.Select(preference => preference.CityRegionId).ToList();
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(cityRegionIds);
				var renoRegions = regions as RenoRegion[] ?? regions.ToArray();
				if (renoRegions.Any())
				{
					var preferenceLookup = contact.LandlordPreference.ListingPreferences.ToLookup(x => x.CityRegionId);
					foreach (var region in renoRegions)
					{
						foreach (var preference in preferenceLookup[region.CityRegionId])
						{
							preference.City = region.City;
							preference.State = region.StateAbbreviation;
							preference.Country = region.CountryAbbreviation;
						}
					}
				}
			}
		}

		public async Task<IEnumerable<int>> GetContactsIdsAsync(int pageNumber, int recordsPerPage)
		{
			return await _contactsDAL.GetContactsIdsAsync(pageNumber, recordsPerPage);
		}

		public async Task IndexByIdContactAsync(int idContact)
		{
			var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);

			if (contactInfo != null)
			{
				var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);

				await _contactsDAL.IndexAsync(contactESInfo);
			}
		}

		public async Task IndexByIdLeadAsync(int idLead)
		{
			var contactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, isAdminMode: true);

			if (contactInfo != null)
			{
				var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);

				await _contactsDAL.IndexAsync(contactESInfo);
			}
		}

		public async Task UpdatePartialByIdContactAsync(int idContact)
		{
			var dbContactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);

			if (dbContactInfo != null)
			{
				var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(dbContactInfo);

				await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
			}
		}

		public async Task UpdatePartialByIdLeadAsync(int idLead)
		{
			var dbContactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, isAdminMode: true);

			if (dbContactInfo != null)
			{
				var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(dbContactInfo);

				await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
			}
		}

		public async Task<ContactESInfo> GetContactESInfoByIdContactAsync(int idContact)
		{
			var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact,
				_applicationUserProvider.GetApplicationUser().CurrentContext?.IdAppUserContext, isAdminMode: true);

			return contactInfo == null
				? null
				: await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);
		}

		public async Task IndexMany(IEnumerable<ContactESInfo> contacts)
		{
			await _contactsDAL.IndexManyAsync(contacts);
		}

		public async Task UpdateLastActiveDateAsync(int idContact, DateTime? dateTime = null)
		{
			//TODO: check if dateTime shouldn't be used in UpdateLastActiveDateAsync
			if (dateTime == null)
			{
				dateTime = DateTime.Now;
			}

			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.UpdateLastActiveDateAsync(idContact, (DateTime)_timeZoneBL.ConvertToServerTimeZone(
				_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString()), user.UTCOffsetMinutes));
		}

		public async Task<IEnumerable<ContactChangeLog>> GetUnprocessedContactChangeLogsAsync()
		{
			var result = await _contactsDAL.GetUnprocessedContactChangeLogsAsync();

			return Mapper.Map<IEnumerable<ContactChangeLog>>(result);
		}

		public async Task<bool> UpdateContactChangeLogStatusAsync(int idContactChangeLog, bool isProcessed)
		{
			return (await _contactsDAL.UpdateContactChangeLogStatusAsync(idContactChangeLog, isProcessed)) > 0;
		}

		public async Task<IEnumerable<ActivityQuestion>> GetActivityQuestionsByTypeAsync(int activityType)
		{
			var result = await _contactsDAL.GetActivityQuestionsByTypeAsync(activityType);

			return Mapper.Map<IEnumerable<ActivityQuestion>>(result);
		}

		public async Task<bool> AddLeadActivityAsync(int idContact, int idLead, int activityType, string comments, string idRecord, string idAgent, IEnumerable<ActivityTypeQuestionAnswer> activityTypeQuestionAnswers)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			idAgent = user.CurrentContext.IdAgent ?? idAgent;
			var activityTypeQuestionAnswersInfo = Mapper.Map<IEnumerable<ActivityTypeQuestionAnswersInfo>>(activityTypeQuestionAnswers);
			var status = await _contactsDAL.AddLeadActivityAsync(user.IdAppUser, idContact, idLead, activityType,
							 idAgent, comments, idRecord, activityTypeQuestionAnswersInfo) > 0;
			return status;
		}

		public async Task<WidgetsStats> GetWidgetsStatsAsync(int idAppUser)
		{
			var result = await _contactsDAL.GetWidgetsStatsByIdAppUserAsync(idAppUser);
			return Mapper.Map<WidgetsStats>(result);
		}

		public async Task<IEnumerable<ActivityType>> GetActivityTypesAsync(bool isCustomer, bool isCompanyLead, string idTeam = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetActivityTypesAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount, user.CurrentContext.IdAgent, isCustomer, isCompanyLead, idTeam);

			return Mapper.Map<IEnumerable<ActivityType>>(result);
		}

		public async Task UpdateContactSharedAgentAsync(int idContact, IEnumerable<IntValue> idAppUsers)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			if (idContact < 0)
			{
				return;
			}

			var sharedIdAppUsers = Mapper.Map<IEnumerable<IntValueInfo>>(idAppUsers);
			var sharedIdAppUsersList = sharedIdAppUsers.ToList();
			await _contactsDAL.UpdateContactSharedAgentAsync(user.CurrentContext.IdAppUserContext, idContact, sharedIdAppUsersList);

			var sharedIdAppUsersESList = sharedIdAppUsersList.Select(i => i.Value).ToList();
			try
			{
				await _contactsDAL.UpdatePartialAsync(idContact, new
				{
					sharedIdAppUsers = sharedIdAppUsersESList
				});

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("update SharedIdAppUsers", ex));
				throw;
			}
		}

		public async Task<IEnumerable<Agent>> GetAgentsDetailsBySharedIdAppUsersAsync(IEnumerable<IntValue> idAppUsers)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var sharedIdAppUsers = Mapper.Map<IEnumerable<IntValueInfo>>(idAppUsers);
			var result = await _contactsDAL.GetAgentsDetailsBySharedIdAppUsersAsync(user.IdAppUser, sharedIdAppUsers);
			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task AddUpdateContactListingPreference(int idContact, ListingPreference listingPreference, string preferenceType)
		{
			var listingPreferenceInfo = Mapper.Map<ListingPreferenceInfo>(listingPreference);
			await _contactsDAL.AddUpdateContactListingPreference(idContact, preferenceType, listingPreferenceInfo);
		}

		public async Task DeleteContactListingPreference(int idListingPreference, string preferenceType)
		{
			await _contactsDAL.DeleteContactListingPreference(idListingPreference, preferenceType);
		}

		public async Task<bool> AddLeadListingAssociationAsync(int idLead, string message, string idListing,
			string title, string propertyThumbnail, string channel)
		{
			var status = (await _contactsDAL.AddLeadListingAssociationAsync(idLead, message, idListing, title,
							  propertyThumbnail, channel) > 0);
			return status;
		}

		public async Task<bool> DeleteLeadListingAssociationAsync(int idLeadRecordAssociation)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var status = (await _contactsDAL.DeleteLeadListingAssociationAsync(idLeadRecordAssociation,
							  user.CurrentContext.IdAppUserContext) > 0);
			return status;
		}

		public async Task<bool> ReassignLeadAsync(int idLead, string idAgent, string comments,
			bool shouldNotifyAgentByEmail, int? idAppUserCityRealtyMember = null,
			int? idAppUserClearingCenterMember = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _contactsDAL.ReassignLeadAsync(user.CurrentContext.IdAppUserContext, idLead, idAgent, comments,
				shouldNotifyAgentByEmail, idAppUserCityRealtyMember, idAppUserClearingCenterMember) > 0;
		}

		public async Task ReassignLeadESAsync(Contact contact)
		{
			await _contactsDAL.UpdatePartialAsync(contact.IdContact, new { idAccount = contact.IdAccount, idAgent = contact.IdAgent, agentName = contact.AgentName, isSubscribedToEmails = contact.SubscribedToEmails, unengaged = contact.Unengaged });
		}
		
		public async Task<Tuple<IEnumerable<SpamEmail>, int>> GetSpamEmailsWithContactCountAsync(int recordsFrom, int recordsTo, string orderBy, bool orderAscending, string searchTerm)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _contactsDAL.GetSpamEmailsWithContactCountAsync(user.CurrentContext.IdAppUserContext, 
				user.CurrentContext.AccountHierarchy,
				recordsFrom,
				recordsTo, 
				orderBy,
				orderAscending, 
				searchTerm);

			return new Tuple<IEnumerable<SpamEmail>, int>(Mapper.Map<IEnumerable<SpamEmail>>(result.Item1), result.Item2);
		}

		public async Task<IEnumerable<string>> GetSpamEmailsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _contactsDAL.GetSpamEmailsAsync(user.CurrentContext.IdAppUserContext, user.CurrentContext.AccountHierarchy);
		}

		public async Task<bool> MarkEmailsAsSpamAsync(IEnumerable<StringValue> emails, bool isSpam)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _contactsDAL.MarkEmailsAsSpamAsync(user.CurrentContext.IdAppUserContext, user.CurrentContext.AccountHierarchy, Mapper.Map<IEnumerable<StringValueInfo>>(emails), isSpam) > 0;
		}

		public async Task<bool> CheckContactIsSpamAsync(int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _contactsDAL.CheckContactIsSpamAsync(user.CurrentContext.IdAppUserContext, user.CurrentContext.AccountHierarchy, idContact) > 0;
		}
	}
}
