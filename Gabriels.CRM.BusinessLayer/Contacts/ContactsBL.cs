using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.LeadCore.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public partial class ContactsBL : BaseBL, IContactsBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingSearchFilters _listingSearchFilters;
		private readonly IListingsDAL _listingsDAL;
		private readonly IAccountDAL _accountDAL;
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;
		private readonly IContactESInfoByContactInfoGetter _contactESInfoByContactInfoGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;
		private readonly IMetadataMapperFactory _metadataMapperFactory;
		private readonly IContactCollectionConsultantProcessor _contactCollectionConsultantProcessor;
		private readonly IContactCollectionParentContactProcessor _contactCollectionParentContactProcessor;

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider,
			IConfigurationBL configurationBL, IListingSearchFilters listingSearchFilters, IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL)
		{
			_contactsDAL = contactsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
			_configurationBL = configurationBL;
			_listingSearchFilters = listingSearchFilters;
			_listingsDAL = listingsDAL;
			_dxServiceProxyBL = dxServiceProxyBL;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider,
			IConfigurationBL configurationBL, IListingSearchFilters listingSearchFilters, IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter,
			IMetadataMapperFactory metadataMapperFactory, IContactCollectionConsultantProcessor contactCollectionConsultantProcessor)
			: this(contactsDAL, timeZoneBL, applicationUserProvider, configurationBL, listingSearchFilters, listingsDAL, dxServiceProxyBL)
		{
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
			_metadataMapperFactory = metadataMapperFactory;
			_contactCollectionConsultantProcessor = contactCollectionConsultantProcessor;
		}

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider,
			IConfigurationBL configurationBL, IListingSearchFilters listingSearchFilters, IListingsDAL listingsDAL, IDXServiceProxyBL dxServiceProxyBL,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IContactESInfoByContactInfoGetter contactESInfoByContactInfoGetter,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter,
			IMetadataMapperFactory metadataMapperFactory, IContactCollectionConsultantProcessor contactCollectionConsultantProcessor,
			IContactCollectionParentContactProcessor contactCollectionParentContactProcessor,
			IAccountDAL accountDAL)
			: this(contactsDAL, timeZoneBL, applicationUserProvider, configurationBL, listingSearchFilters, listingsDAL, dxServiceProxyBL)
		{
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
			_contactESInfoByContactInfoGetter = contactESInfoByContactInfoGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
			_metadataMapperFactory = metadataMapperFactory;
			_contactCollectionConsultantProcessor = contactCollectionConsultantProcessor;
			_contactCollectionParentContactProcessor = contactCollectionParentContactProcessor;
			_accountDAL = accountDAL;
		}

		public async Task<Contact> GetContactByIdContactAsync(int idContact, bool includeCustomerInfo = false)
		{
			return await GetContact(async () =>
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, user.IdAppUser, includeCustomerInfo);

				return Mapper.Map<Contact>(contactInfo);
			});
		}

		public async Task<Contact> GetContactByIdLeadAsync(int idLead)
		{
			return await GetContact(async () =>
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var contactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, user.IdAppUser);

				return Mapper.Map<Contact>(contactInfo);
			});
		}

		public async Task<ContactResult> CreateContactAsync(Contact contact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			string idAgent = (user.RecordType == RecordType.Agent || user.RecordType == RecordType.Consultant || user.RecordType == RecordType.Manager || user.RecordType == RecordType.TeamMember)
							&& string.IsNullOrEmpty(contact.IdAgent) ? user.IdAgent : contact.IdAgent;

			if (idAgent == "0") idAgent = null;

			if (contact.SecondaryOwners != null
				&& contact.SecondaryOwners.FirstOrDefault(item => item.IdAppUser == user.IdAppUser) != null
				&& string.Equals(idAgent, user.IdAgent, StringComparison.CurrentCultureIgnoreCase))
			{
				idAgent = null;
			}

			contact.Birthday =
				_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes)
					.ToString();
			contact.Anniversary =
				_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes)
					.ToString();
			contact.PurchaseDate =
				_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes)
					.ToString();
			contact.DateCreated = contact.LastActive = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString()), user.UTCOffsetMinutes).ToString();

			await ProcessCityRegionId(contact);

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			//using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			//{
			var contactResultInfo = await _contactsDAL.CreateContactAsync(contactInfo, user.Website.IdWebsite, user.IdAppUser, user.IdAccountGroup, user.IdAccount, idAgent);

			if (_elasticSearchConfigurationProvider.Enabled && !contactResultInfo.IsDuplicate)
			{
				contactInfo.IdContact = contactResultInfo.IdContact;
				contactInfo.IdLead = contactResultInfo.IdLead;
				contactInfo.IdWebsite = user.Website.IdWebsite;
				contactInfo.IdAccountGroup = user.IdAccountGroup;
				contactInfo.IdAccount = user.IdAccount;
				contactInfo.IdAgent = idAgent;

				var email = contactInfo.Emails.FirstOrDefault() != null ? contactInfo.Emails.First().Email : "";
				// create filter fields dictionary to check for duplicate contacts by name and email, use JsonProperty name and for nested fields use the full path
				var fields = new Dictionary<string, object> { { "emails.email", email }, { "name", contactInfo.Name } };
				// get duplicated contacts
				var duplicatedContacts = await _contactsDAL.SearchContactsByFields(user.IdAccountGroup, user.IdAccount, idAgent, fields, 0, 1, "datecreated", false);
				
				if (duplicatedContacts == null)
				{
					contactResultInfo.Message = "Error Checking for Duplicated Contacts";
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
						contactResultInfo.Message = string.Format("Duplicated Contact : {0} / {1}", contactInfo.Name, email);
						contactResultInfo.IdContact = -1;
					}
				}					
			}

			//	transaction.Complete();

			return Mapper.Map<ContactResult>(contactResultInfo);
			//}
		}

		public async Task<ContactResult> UpdateContactAsync(Contact contact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			contact.Birthday =
				_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes)
					.ToString();
			contact.Anniversary =
				_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes)
					.ToString();
			contact.PurchaseDate =
				_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes)
					.ToString();
			contact.LastActive = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString()), user.UTCOffsetMinutes).ToString();

			await ProcessCityRegionId(contact);

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			//using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			//{
			var contactResultInfo = await _contactsDAL.UpdateContactAsync(contactInfo, user.Website.IdWebsite, user.IdAppUser);

			if (_elasticSearchConfigurationProvider.Enabled && !contactResultInfo.IsDuplicate && contactResultInfo.IdContact > 0)
			{
				var dbContactInfo = await _contactsDAL.GetContactByIdContactAsync(contact.IdContact, user.IdAppUser);

				var email = dbContactInfo.Emails.FirstOrDefault() != null ? dbContactInfo.Emails.First().Email : "";
				// create filter fields dictionary to check for duplicate contacts by name and email, use JsonProperty name and for nested fields use the full path
				var fields = new Dictionary<string, object> { { "emails.email", email }, { "name", dbContactInfo.Name } };
				// get duplicated contacts
				var duplicatedContacts = await _contactsDAL.SearchContactsByFields(user.IdAccountGroup, user.IdAccount, dbContactInfo.IdAgent, fields, 0, 1, "datecreated", false);

				if (duplicatedContacts == null)
				{
					contactResultInfo.Message = "Error Checking for Duplicated Contacts";
				}
				else
				{
					if (duplicatedContacts.Item2 == 0 || (duplicatedContacts.Item2 == 1 && duplicatedContacts.Item1.First().Id == contact.IdContact))
					{
						var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(dbContactInfo);

						await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
					}
					else
					{
						contactResultInfo.IsDuplicate = true;
						contactResultInfo.Message = string.Format("Duplicated Contact : {0} / {1}", dbContactInfo.Name, email);
						contactResultInfo.IdContact = -1;
					}
				}
			}

			//	transaction.Complete();

			return Mapper.Map<ContactResult>(contactResultInfo);
			//}
		}

		public async Task<bool> DeleteContactAsync(int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			//using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			//{
			var isSuccessfull = await _contactsDAL.DeleteContactAsync(idContact) > 0;

			if (isSuccessfull && _elasticSearchConfigurationProvider.Enabled)
			{
				await _contactsDAL.DeleteByIdAsync(idContact);
			}

			//transaction.Complete();

			return isSuccessfull;
			//}
		}
		public async Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactFamilyMembersByIdContactAsync(idContact);

			return Mapper.Map<IEnumerable<ContactFamilyMember>>(result);
		}

		public async Task AddContactNoteAsync(ContactNote contactNote)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.AddContactNoteAsync(user.IdAppUser, Mapper.Map<ContactNoteInfo>(contactNote));
		}

		public async Task UpdateContactNoteAsync(ContactNote contactNote)
		{
			await _contactsDAL.UpdateContactNoteAsync(Mapper.Map<ContactNoteInfo>(contactNote));
		}

		public async Task DeleteContactNoteAsync(int idContactNote)
		{
			await _contactsDAL.DeleteContactNoteAsync(idContactNote);
		}

		public async Task<Tuple<IEnumerable<ContactNote>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0,
			int? recordsTo = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetContactNotesAsync(idContact, user.IdAppUser, recordsFrom, recordsTo);

			return new Tuple<IEnumerable<ContactNote>, int>(Mapper.Map<IEnumerable<ContactNote>>(result.Item1), result.Item2);
		}

		public async Task<IEnumerable<Contact>> GetContactsWithFilterAsync(string idAgent = null, string idContacts = null,
			int? idContactGroup = null,
			string tag = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "name",
			bool orderAscending = true, bool? includeCompanyDetails = null,
			IEnumerable<ContactType> contactTypes = null, IEnumerable<ContactType> excludedContactTypes = null,
			IEnumerable<IntValue> leadStatuses = null, IEnumerable<IntValue> leadTypes = null, string leadFlag = null, int? idAppUserConsultant = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var enableAgentContactGroup = _configurationBL.IsConfigurationFeatureEnabled("enableAgentContactGroup");

			idAgent = !string.IsNullOrEmpty(user.IdAgent) ? user.IdAgent : idAgent;

			if (string.Equals(idAgent, "-1")) idAgent = string.Empty;

			var result = await _contactsDAL.GetContactsWithFilterAsync(enableAgentContactGroup, user.IdAccountGroup, user.IdAccount, idAgent,
							idContacts, idContactGroup, tag, recordsFrom,
							recordsTo, searchTerm, orderBy, orderAscending, includeCompanyDetails,
							Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes),
							Mapper.Map<IEnumerable<ContactTypeInfo>>(excludedContactTypes),
							Mapper.Map<IEnumerable<IntValueInfo>>(leadStatuses), Mapper.Map<IEnumerable<IntValueInfo>>(leadTypes), leadFlag, idAppUserConsultant);

			foreach (var contact in result)
			{
				if (!string.IsNullOrEmpty(contact.ContactTypeIds))
				{
					contact.ContactTypes = contact.ContactTypeIds.Split(new[] { "^" }, StringSplitOptions.RemoveEmptyEntries).ToList()
						.ConvertAll(item => new ContactTypeInfo
						{
							IdContactType = int.Parse(item)
						});
				}

				if (contact.IdCompany.HasValue || !string.IsNullOrEmpty(contact.CompanyName))
				{
					contact.Company = new ContactCompanyInfo
					{
						IdCompany = contact.IdCompany,
						Name = contact.CompanyName,
						EmployeeCount = contact.EmployeeCount
					};
				}
			}

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<Contact>> SearchContactsAsync(
																	string idAgent = null,
																	string idContacts = null,
																	int? idContactGroup = null,
																	string tag = null,
																	int recordsFrom = 0,
																	int? recordsTo = null,
																	string searchTerm = null,
																	string orderBy = "name",
																	bool orderAscending = true,
																	IEnumerable<ContactType> contactTypes = null,
																	IEnumerable<ContactType> excludedContactTypes = null,
																	IEnumerable<IntValue> leadStatuses = null,
																	IEnumerable<IntValue> leadTypes = null,
																	string leadFlag = null,
																	int? idAppUserConsultant = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var enableAgentContactGroup = _configurationBL.IsConfigurationFeatureEnabled("enableAgentContactGroup");

			var teamMembersIdAgents = (await _accountDAL.GetTeamMembersByTeamLeadIdAppUserAsync(user.IdAppUser)).Select(item => item.IdAgent);

			//if id agent is among team members then we dont filter by other team members
			if (teamMembersIdAgents.Contains(idAgent)) teamMembersIdAgents = null;

			//id agent can be sent for when filtering for agent team members
			if ((string.Equals(idAgent, "-1") || string.IsNullOrEmpty(idAgent)) && !string.IsNullOrEmpty(user.IdAgent))
			{
				idAgent = user.IdAgent;
			}
			else if (string.Equals(idAgent, "-1"))
			{
				idAgent = string.Empty;
			}

			int? idAppUserAgent = null;

			var enableAgentConsultant = _configurationBL.IsConfigurationFeatureEnabled("enableAgentConsultant");

			if (!string.IsNullOrEmpty(user.IdAgent) && enableAgentConsultant)
				idAppUserAgent = user.IdAppUser;

			var idContactsCollection = !string.IsNullOrEmpty(idContacts)
										? idContacts.Split(new[] { "," }, StringSplitOptions.None).ToList().ConvertAll(int.Parse) : Enumerable.Empty<int>();

			var idTagCollection = !string.IsNullOrEmpty(tag)
										? tag.Split(new[] { "," }, StringSplitOptions.None).ToList().ConvertAll(item => new IntValueInfo { Value = int.Parse(item) }) : Enumerable.Empty<IntValueInfo>();

			var tags = !string.Equals(tag, "-1") ? (IEnumerable<string>)(await _contactsDAL.GetTagsByIdsAsync(idTagCollection)).ToList().ConvertAll(item => item.Key) : new[] { tag };

			var contactTypeKeys = contactTypes != null
									? await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactTypes.ToList().ConvertAll(item => item.IdContactType))
									: Enumerable.Empty<string>();

			var excludedContactTypeKeys = excludedContactTypes != null
									? await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(excludedContactTypes.ToList().ConvertAll(item => item.IdContactType))
									: Enumerable.Empty<string>();

			var leadStatusKeys = leadStatuses != null
									? await _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeysByIdsAsync(leadStatuses.ToList().ConvertAll(item => item.Value))
									: Enumerable.Empty<string>();

			var leadTypeKeys = leadTypes != null
									? await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeysByIdsAsync(leadTypes.ToList().ConvertAll(item => item.Value))
									: Enumerable.Empty<string>();

			var contactGroup = idContactGroup.HasValue
				? (await _contactsDAL.GetContactGroupsByIdsAsync(new List<IntValueInfo> { new IntValueInfo { Value = idContactGroup.Value } })).FirstOrDefault()
				: null;

			var contacts = await _contactsDAL.SearchContactsAsync(enableAgentContactGroup, user.IdAccountGroup, user.IdAccount, idAgent?.ToLower(), idAppUserAgent,
							idContactsCollection, (contactGroup != null ? contactGroup.Key : null), tags, recordsFrom,
							recordsTo - recordsFrom, searchTerm?.ToLower(), orderBy, orderAscending,
							contactTypeKeys, excludedContactTypeKeys, leadStatusKeys, leadTypeKeys, leadFlag, idAppUserConsultant,
							_configurationBL.AllowBrokerAccessAgentContacts(), _configurationBL.AllowAgentAccessBrokerContacts(),
							teamMembersIdAgents);

			var contactInfoCollection = await Task.WhenAll(contacts.Item1.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection);

			if (result.Any())
			{
				result.First().TotalResults = contacts.Item2;
			}

			await _contactCollectionParentContactProcessor.ProcessAsync(result);

			await _contactCollectionConsultantProcessor.ProcessAsync(result);

			return result;
		}

		public async Task<Tuple<IEnumerable<ContactAssignment>, int>> SearchContactsByAgentAndDateAssignedAsync(
														string idAgent,
														DateTime startAssignedDate,
														DateTime endAssignedDate,
														int recordsFrom = 0,
														int? recordsTo = null,
														string orderBy = "dateassigned",
														bool orderAscending = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var startAssignedServerDate = (DateTime)_timeZoneBL.ConvertToServerTimeZone(startAssignedDate, user.UTCOffsetMinutes);
			var endAssignedServerDate = (DateTime)_timeZoneBL.ConvertToServerTimeZone(endAssignedDate, user.UTCOffsetMinutes);

			var contactESInfoTuple = await _contactsDAL.SearchContactsByAgentAndDateAssignedAsync(user.IdAccountGroup, user.IdAccount, idAgent?.ToLower(), startAssignedServerDate, endAssignedServerDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending);

			var contactAssignmentInfoCollection = Mapper.Map<IEnumerable<ContactAssignmentInfo>>(contactESInfoTuple.Item1);

			if (contactAssignmentInfoCollection.Any())
			{
				var inquiryData = (await _contactsDAL.GetInquiryDataByIdContactsAsync(contactAssignmentInfoCollection.Select(item => new IntValueInfo { Value = item.IdContact }))).ToDictionary(item => item.IdContact, item => item);

				if (inquiryData.Any())
				{
					foreach (ContactAssignmentInfo contact in contactAssignmentInfoCollection.Where(c => inquiryData.ContainsKey(c.IdContact)))
					{
						contact.InquiryInfo = inquiryData[contact.IdContact].InquiryInfo;
						contact.InquirySource = inquiryData[contact.IdContact].InquirySource;
					}
				}
			}

			var contacts = Mapper.Map<IEnumerable<ContactAssignment>>(contactAssignmentInfoCollection);

			return new Tuple<IEnumerable<ContactAssignment>, int>(contacts, contactESInfoTuple.Item2);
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

			var rules = JsonConvert.DeserializeObject<Dictionary<string, int>>(followUpConfiguration.Rules);

			if (rules.ContainsKey(status))
			{
				var inactiveDays = rules[status];
				DateTime? start = followUpToday ? (DateTime?)DateTime.Today.AddDays(-(inactiveDays + 1)) : null;
				var endDate = followUpToday ? DateTime.Today.AddDays(-inactiveDays) : DateTime.Today.AddDays(-(inactiveDays + 1));

				var contactESInfoTuple = await _contactsDAL.SearchFollowUpContactsAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent?.ToLower(), start, endDate, recordsFrom, recordsTo - recordsFrom, orderBy, orderAscending, status);

				var contactFollowUpInfoCollection = Mapper.Map<IEnumerable<ContactFollowUpInfo>>(contactESInfoTuple.Item1);

				if (contactFollowUpInfoCollection.Any())
				{
					var lastActivityData = (await _contactsDAL.GetLastActivityInfoByIdContactsAsync(contactFollowUpInfoCollection.Select(item => new IntValueInfo { Value = item.IdContact }))).ToDictionary(item => item.IdContact, item => item);

					if (lastActivityData.Any())
					{
						foreach (var contact in contactFollowUpInfoCollection.Where(c => lastActivityData.ContainsKey(c.IdContact)))
						{
							contact.LastActivity = lastActivityData[contact.IdContact].ActivityDescription;
							contact.Comments = lastActivityData[contact.IdContact].Comments;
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

		public async Task<IEnumerable<ContactCompany>> GetContactCompaniesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetContactCompaniesByIdWebsiteAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<ContactCompany>>(result);
		}

		public async Task<IEnumerable<Contact>> GetShowingAgentsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetShowingAgentsAsync(user.IdAccountGroup, user.IdAccount);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<ContactFamilyMember> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name,
			string email, IEnumerable<ContactType> contactTypes)
		{
			var result =
				await
					_contactsDAL.ConvertContactFamilyMemberToContactAsync(idContactFamilyMember, name, email,
						Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes));

			return Mapper.Map<ContactFamilyMember>(result);
		}

		public async Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactType> contactTypes)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.ConvertContactToLeadAsync(idContact, Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes), user.Token);
		}

		private async Task<Contact> GetContact(Func<Task<Contact>> contactProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var contact = await contactProvider();

			if (contact != null)
			{
				contact.DateCreated =
					_timeZoneBL.ConvertDateTimeToString(
						_timeZoneBL.ConvertToLocalDateTime(contact.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.Birthday =
					_timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.Birthday, user.UTCOffsetMinutes),
						DateFormat) ?? String.Empty;
				contact.Anniversary =
					_timeZoneBL.ConvertDateTimeToString(
						_timeZoneBL.ConvertToLocalDateTime(contact.Anniversary, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.PurchaseDate =
					_timeZoneBL.ConvertDateTimeToString(
						_timeZoneBL.ConvertToLocalDateTime(contact.PurchaseDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.LastActive =
					_timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.LastActive, user.UTCOffsetMinutes),
						DateFormat) ?? String.Empty;

				if (contact.FamilyMembers != null)
				{
					contact.FamilyMembers.ForEach(
						familyMember =>
						{
							familyMember.Birthday =
								_timeZoneBL.ConvertDateTimeToString(
									_timeZoneBL.ConvertToLocalDateTime(familyMember.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
						});
				}

				if (contact.ContactInquiries != null)
				{
					contact.ContactInquiries.ForEach(contactInquiry =>
					{
						contactInquiry.DateCreated =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(contactInquiry.DateCreated, user.UTCOffsetMinutes), DateFormat) ??
							String.Empty;
						if (contactInquiry.RecordType == RecordType.Listing && String.IsNullOrEmpty(contactInquiry.SEOUrl))
						{
							string[] parts = contactInquiry.IdRecord.Split('-');
							contactInquiry.SEOUrl = parts.Length > 3
								? String.Format("http://{0}/id/{1}-{2}", user.Website.WebsiteUrl, parts[2], parts[3])
								: String.Format("http://{0}/id/{1}", user.Website.WebsiteUrl, contactInquiry.IdRecord);
						}
					});
				}

				if (contact.SavedSearches != null)
				{
					contact.SavedSearches.ForEach(search =>
					{
						search.DateCreated =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(search.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
						if (!String.IsNullOrEmpty(search.SearchLocation))
						{
							string[] locations = Convert.ToString(search.SearchLocation).Split(';');
							List<string> locationParts =
								locations.Select(Loc => Loc.Contains(":") ? Loc.Split(':')[0].Replace("^", ", ") : Loc.Replace("^", ", "))
									.ToList();
							search.SearchLocation = String.Join(";", locationParts.ToArray());
						}
						else
						{
							search.SearchLocation = "";
						}

						search.DisplayTitle = (String.IsNullOrEmpty(search.SearchLocation)
							? search.DisplayTitle
							: String.Format("{0} - {1}", search.DisplayTitle, search.SearchLocation));
					});
				}

				if (contact.SavedListings != null)
				{
					List<Listing> viewedlistings = contact.SavedListings.Where(L => !L.IsSaved).ToList();
					List<string> savedIds = contact.SavedListings.Where(L => L.IsSaved).Select(L => L.IdListing).ToList();

					//removing viewed listings from saved
					IEnumerable<string> ids =
						(from s in viewedlistings where !savedIds.Contains(s.IdListing) select s.IdListing).ToArray();

					IEnumerable<Dictionary<string, string>> listings =
						await _contactsDAL.GetContactsViewedEneListingsByIdsAsync(user.Website.IdWebsite, ids);
					foreach (Dictionary<string, string> listingDictionary in listings)
					{
						Listing savedListing =
							contact.SavedListings.FirstOrDefault(
								M => M.IdListing == listingDictionary["IdListing"] && String.IsNullOrEmpty(M.Title));
						if (savedListing != null)
						{
							var listing = GetListingFromDictionary(listingDictionary);
							savedListing.Title = savedListing.DisplayTitle = listing.Title;
						}
					}
					contact.SavedListings = contact.SavedListings.Where(L => !String.IsNullOrEmpty(L.Title)).ToList();
					contact.SavedListings.ForEach(
						savedlisting =>
						{
							savedlisting.DateCreated =
								_timeZoneBL.ConvertDateTimeToString(
									_timeZoneBL.ConvertToLocalDateTime(savedlisting.DateCreated, user.UTCOffsetMinutes), DateFormat) ??
								String.Empty;
						});
				}

				if (contact.CalendarEvents != null)
				{
					contact.CalendarEvents.ForEach(calendarEvent =>
					{
						calendarEvent.DateCreated =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(calendarEvent.DateCreated, user.UTCOffsetMinutes), DateFormat) ??
							String.Empty;
						calendarEvent.StartDate =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(calendarEvent.StartDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
						calendarEvent.EndDate =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(calendarEvent.EndDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
					});
				}

				if (contact.DripMarketingCampaigns != null)
				{
					contact.DripMarketingCampaigns.ForEach(
						dripCampaign =>
						{
							dripCampaign.DateCreated =
								_timeZoneBL.ConvertDateTimeToString(
									_timeZoneBL.ConvertToLocalDateTime(dripCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ??
								String.Empty;
						});
				}

				if (contact.ListingSearchCampaigns != null)
				{
					contact.ListingSearchCampaigns.ForEach(listingSearchCampaign =>
					{
						listingSearchCampaign.DateCreated =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(listingSearchCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ??
							String.Empty;
						listingSearchCampaign.DateUnsubscribed =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(listingSearchCampaign.DateUnsubscribed, user.UTCOffsetMinutes), DateFormat) ??
							String.Empty;
						listingSearchCampaign.SerializedFilters =
							_listingSearchFilters.ToJson(listingSearchCampaign.SerializedFilters);
					});
				}

				if (contact.LaunchStatuses != null)
				{
					var ix = 0;
					contact.LaunchStatuses.ForEach(launchStatus =>
					{
						launchStatus.DateCreated =
							_timeZoneBL.ConvertDateTimeToString(
								_timeZoneBL.ConvertToLocalDateTime(launchStatus.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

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

				if (contact.UploadedProtectedFiles != null)
				{
					contact.UploadedProtectedFiles.ForEach(
						uploadedProtectedFile =>
						{
							uploadedProtectedFile.DateCreated =
								_timeZoneBL.ConvertDateTimeToString(
									_timeZoneBL.ConvertToLocalDateTime(uploadedProtectedFile.DateCreated, user.UTCOffsetMinutes), DateTimeFormat) ??
								String.Empty;
						});
				}
			}

			return contact;
		}

		public async Task<Tuple<IEnumerable<Listing>, long>> GetMatchedListingsAsync(decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<ContactLocation> locations, IEnumerable<ContactArea> areas, IEnumerable<PropertyType> propertyTypes, IEnumerable<Channel> channels, int recordsFrom, int recordsTo)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var filters = EndecaUtility.GetWebsiteFilters(user.Website.IdWebsite, user.IdAccount, user.IdAccountGroup);

			var refinements = new List<long>();

			if (locations != null)
			{
				refinements.AddRange(from location in locations
									 where !string.IsNullOrEmpty(location.Region)
									 select long.Parse(location.Region.Split(':')[0]));
			}
			if (areas != null)
			{
				refinements.AddRange(from area in areas
									 where !string.IsNullOrEmpty(area.Region)
									 select long.Parse(area.Region.Split(':')[0]));
			}

			if (propertyTypes != null)
			{
				refinements.AddRange(GetFilterOptions("PropertyType", propertyTypes.ToList().ConvertAll(item => item.Name), filters));
			}

			if (channels != null)
			{
				refinements.AddRange(GetFilterOptions("Channel", channels.ToList().ConvertAll(item => item.Name), filters));
			}

			var listings = await _listingsDAL.GetMatchedListingsAsync(user.Website.IdWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements,
						new List<string>
						{
							"Address",
							"AddressCity",
							"AddrStateAbbr",
							"AddrZip",
							"Price",
							"Bedroom",
							"BathsFull",
							"IdListing",
							"CodeListingType",
							"IdAgents"
						}, recordsFrom, recordsTo);

			return new Tuple<IEnumerable<Listing>, long>(listings.Item1.ToList().ConvertAll(GetListingFromDictionary), listings.Item2);
		}

		public async Task<IEnumerable<ContactTag>> GetContactTagsAsync(bool includePredefined = true, bool includeCompany = true, bool includeCreatedByInfo = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var enableAgentContactGroup = _configurationBL.IsConfigurationFeatureEnabled("enableAgentContactGroup");

			var result =
				await _contactsDAL.GetContactTagsAsync(user.IdAppUser, includePredefined, includeCompany, includeCreatedByInfo, enableAgentContactGroup);

			return Mapper.Map<IEnumerable<ContactTag>>(result);
		}

		public async Task<IEnumerable<ContactTag>> GetContactTagsByIdAgentAsync(string idAgentSelected)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result =
				await _contactsDAL.GetContactTagsByIdAgentAsync(user.IdAppUser, user.IdAgent ?? idAgentSelected);

			return Mapper.Map<IEnumerable<ContactTag>>(result);
		}

		public async Task<ContactTag> CreateContactTagAsync(ContactTag contactTag)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.CreateContactTagAsync(Mapper.Map<ContactTagInfo>(contactTag), user.IdAppUser);

			return Mapper.Map<ContactTag>(result);
		}

		public async Task UpdateContactTagAsync(ContactTag contactTag)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			await _contactsDAL.UpdateContactTagAsync(Mapper.Map<ContactTagInfo>(contactTag), user.IdAppUser);
		}

		public async Task RemoveContactTagAsync(IEnumerable<IntValue> idTags)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.RemoveContactTagAsync(Mapper.Map<IEnumerable<IntValueInfo>>(idTags), user.IdAppUser);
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
					Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), user.Token);
		}

		public async Task FlagContactsAsync(IEnumerable<StringValue> flags, IEnumerable<IntValue> idContacts)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await
				_contactsDAL.FlagContactsAsync(Mapper.Map<IEnumerable<StringValueInfo>>(flags),
					Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), user.CurrentContext.IdAppUserContext);
		}

		public async Task<ContactGroup> CreateContactGroupAsync(ContactGroup contactGroup)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.CreateContactGroupAsync(Mapper.Map<ContactGroupInfo>(contactGroup), user.IdAppUser);

			return Mapper.Map<ContactGroup>(result);

		}

		public async Task<IEnumerable<ContactGroup>> GetContactGroupsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result =
				await _contactsDAL.GetContactGroupsAsync(user.IdAppUser);

			return Mapper.Map<IEnumerable<ContactGroup>>(result);
		}

		public async Task DeleteContactGroupAsync(int idContactGroup)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			await _contactsDAL.DeleteContactGroupAsync(idContactGroup, user.IdAppUser);
		}

		public async Task MoveContactsToContactGroupAsync(IEnumerable<IntValue> idContacts, int idContactGroup)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await
				_contactsDAL.MoveContactsToContactGroupAsync(Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), idContactGroup, user.IdAppUser);
		}

		public async Task<IEnumerable<AgentMatchingResidentialBuyers>> GetMatchingResidentialBuyersResultsFromOtherAgentsAsync(int idContact)
		{
			var result = await _contactsDAL.GetMatchingResidentialBuyersResultsFromOtherAgentsAsync(idContact);

			return Mapper.Map<IEnumerable<AgentMatchingResidentialBuyers>>(result);
		}

		public async Task<IEnumerable<Contact>> GetOwnMatchingResidentialBuyersResultsAsync(int idContact)
		{
			var result = await _contactsDAL.GetOwnMatchingResidentialBuyersResultsAsync(idContact);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<Contact>> GetMatchingResidentialBuyersByAgentAsync(int idAppUser, int idContact)
		{
			var result = await _contactsDAL.GetMatchingResidentialBuyersByAgentAsync(idAppUser, idContact);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<AgentMatchingRenters>> GetMatchingRentersResultsFromOtherAgentsAsync(int idContact)
		{
			var result = await _contactsDAL.GetMatchingRentersResultsFromOtherAgentsAsync(idContact);

			return Mapper.Map<IEnumerable<AgentMatchingRenters>>(result);
		}

		public async Task<IEnumerable<Contact>> GetOwnMatchingRentersResultsAsync(int idContact)
		{
			var result = await _contactsDAL.GetOwnMatchingRentersResultsAsync(idContact);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<Contact>> GetMatchingRentersByAgentAsync(int idAppUser, int idContact)
		{
			var result = await _contactsDAL.GetMatchingRentersByAgentAsync(idAppUser, idContact);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<ETeamMember>> GetETeamMembersAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetETeamMembersAsync(user.IdAppUser);

			return Mapper.Map<IEnumerable<ETeamMember>>(result);
		}

		public async Task<IEnumerable<Contact>> GetMatchingResidentialBuyersResultsByIdListingAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetMatchingResidentialBuyersResultsByIdListingAsync(idListing, user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<ContactConsultant>> GetConsultantsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetConsultantsAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<ContactConsultant>>(result);
		}

		public async Task<IEnumerable<ContactConsultant>> GetGTSConsultantsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetGTSConsultantsAsync(user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<ContactConsultant>>(result);
		}

		public bool IsElasticSearchConfigurationEnabled()
		{
			return _elasticSearchConfigurationProvider.Enabled;
		}

		private Listing GetListingFromDictionary(Dictionary<string, string> listingDictionary)
		{
			// get listing price
			var listingPrice = listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("Price")).Value;
			decimal numericListingPrice;
			// if a price exists, and it's a valid decimal value
			if (!String.IsNullOrEmpty(listingPrice) && decimal.TryParse(listingPrice, out numericListingPrice))
			{
				// format it to be used in the title builder
				listingPrice = decimal.Parse(listingPrice).FormatAsPrice(0, currencySymbol: "$");
			}

			var titleParts = new List<string>
			{
				listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("Address")).Value,
				listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("AddrCity")).Value,
				listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("AddrStateAbbr")).Value,
				listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("AddrZip")).Value
			};
			titleParts.RemoveAll(String.IsNullOrEmpty);
			var titleBuilder = new StringBuilder(string.Join(", ", titleParts));

			if (!String.IsNullOrEmpty(listingPrice))
			{
				titleBuilder.AppendFormat(" {0}", listingPrice);
			}

			titleBuilder.AppendFormat(" {0} BD / {1} BA",
				listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("Bedroom")).Value,
				listingDictionary.FirstOrDefault(kvp => kvp.Key.Contains("BathsFull")).Value);

			var title = titleBuilder.ToString();

			var listing = new Listing
			{
				Title = title,
				DisplayTitle = title
			};

			var codeListingType = listingDictionary.ContainsKey("CodeListingType") ? listingDictionary["CodeListingType"] : string.Empty;

			listing.Channel = GetChannelByCodeListingType(codeListingType);

			if (listingDictionary.ContainsKey("IdListing"))
			{
				listing.IdListing = listingDictionary["IdListing"];
			}

			if (listingDictionary.ContainsKey("IdAgents"))
			{
				listing.IdAgents = listingDictionary["IdAgents"].Split('^').ToList();
			}

			return listing;
		}

		private string GetChannelByCodeListingType(string codeListingType)
		{
			switch (codeListingType.ToUpper())
			{
				case "S":
					return "Sales";
				case "R":
					return "Rentals";
				case "F":
					return "Foreclosure";
				default:
					return "Unavailable";
			}
		}

		private List<long> GetFilterOptions(string filterName, IEnumerable<string> valueNames, Dictionary<string, List<KeyValuePair<string, string>>> filters)
		{
			var result = new List<long>();

			if (filters != null && valueNames != null)
			{
				if (filters.ContainsKey(filterName))
				{
					foreach (var valueName in valueNames)
					{
						var refinement = filters[filterName].FirstOrDefault(kvp => string.Equals(kvp.Key, valueName, StringComparison.InvariantCultureIgnoreCase));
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
			if (contact.RenterPreference != null && contact.RenterPreference.CityRegionId > 0)
			{
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(new List<decimal> { contact.RenterPreference.CityRegionId });
				var renoRegions = regions as RenoRegion[] ?? regions.ToArray();
				if (renoRegions.Any())
				{
					var region = renoRegions.First();
					contact.RenterPreference.City = region.City;
					contact.RenterPreference.State = region.StateAbbreviation;
					contact.RenterPreference.Country = region.CountryAbbreviation;
				}
			}
			if (contact.SellerPreference != null && contact.SellerPreference.CityRegionId > 0)
			{
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(new List<decimal> { contact.SellerPreference.CityRegionId });
				var renoRegions = regions as RenoRegion[] ?? regions.ToArray();
				if (renoRegions.Any())
				{
					var region = renoRegions.First();
					contact.SellerPreference.City = region.City;
					contact.SellerPreference.State = region.StateAbbreviation;
					contact.SellerPreference.Country = region.CountryAbbreviation;
				}
			}
			if (contact.LandlordPreference != null && contact.LandlordPreference.CityRegionId > 0)
			{
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(new List<decimal> { contact.LandlordPreference.CityRegionId });
				var renoRegions = regions as RenoRegion[] ?? regions.ToArray();
				if (renoRegions.Any())
				{
					var region = renoRegions.First();
					contact.LandlordPreference.City = region.City;
					contact.LandlordPreference.State = region.StateAbbreviation;
					contact.LandlordPreference.Country = region.CountryAbbreviation;
				}
			}
		}

		public async Task<IEnumerable<int>> GetContactsIdsAsync(int pageNumber, int recordsPerPage)
		{
			return await _contactsDAL.GetContactsIdsAsync(pageNumber, recordsPerPage);
		}

		public async Task IndexByIdContactAsync(int idContact)
		{
			if (_elasticSearchConfigurationProvider.Enabled)
			{
				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);

				if (contactInfo != null)
				{
					var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);

					await _contactsDAL.IndexAsync(contactESInfo);
				}
			}
		}

		public async Task IndexByIdLeadAsync(int idLead)
		{
			if (_elasticSearchConfigurationProvider.Enabled)
			{
				var contactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, isAdminMode: true);

				if (contactInfo != null)
				{
					var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);

					await _contactsDAL.IndexAsync(contactESInfo);
				}
			}
		}

		public async Task UpdatePartialByIdContactAsync(int idContact)
		{
			if (_elasticSearchConfigurationProvider.Enabled)
			{
				var dbContactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);

				if (dbContactInfo != null)
				{
					var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(dbContactInfo);

					await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
				}
			}
		}

		public async Task UpdatePartialByIdLeadAsync(int idLead)
		{
			if (_elasticSearchConfigurationProvider.Enabled)
			{
				var dbContactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, isAdminMode: true);

				if (dbContactInfo != null)
				{
					var contactESInfo = await _contactESInfoByContactInfoGetter.GetRecordAsync(dbContactInfo);

					await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
				}
			}
		}

		public async Task<ContactESInfo> GetContactESInfoByIdContactAsync(int idContact)
		{
			if (_elasticSearchConfigurationProvider.Enabled)
			{
				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);
				if (contactInfo != null)
				{
					return await _contactESInfoByContactInfoGetter.GetRecordAsync(contactInfo);
				}
			}
			return null;
		}

		public async Task IndexMany(IEnumerable<ContactESInfo> contacts)
		{
			await _contactsDAL.IndexManyAsync(contacts);
		}

		public async Task UpdateLastActiveDateAsync(int idContact, DateTime? dateTime = null)
		{
			if (_elasticSearchConfigurationProvider.Enabled)
			{
				if (dateTime == null) dateTime = DateTime.Now;

				var user = _applicationUserProvider.GetApplicationUser();

				await _contactsDAL.UpdateLastActiveDateAsync(idContact, (DateTime)_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(DateTime.Now.ToString()), user.UTCOffsetMinutes));
			}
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
			idAgent = user.IdAgent ?? idAgent;
			var activityTypeQuestionAnswersInfo = Mapper.Map<IEnumerable<ActivityTypeQuestionAnswersInfo>>(activityTypeQuestionAnswers);
			bool status =
				(await
					_contactsDAL.AddLeadActivityAsync(user.IdAppUser, idContact, idLead, activityType, idAgent, comments, idRecord,
						activityTypeQuestionAnswersInfo) > 0);
			return status;
		}
	}
}
