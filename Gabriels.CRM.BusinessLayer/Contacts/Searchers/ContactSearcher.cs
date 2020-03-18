using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public class ContactSearcher : BaseBL, IContactSearcher
	{
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsDAL _contactsDAL;
		private readonly IContactsGetter _contactsGetter;
		private readonly IContactsForClearingCenterManagerGetter _contactsForClearingCenterManagerGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;
		private readonly IMetadataMapperFactory _metadataMapperFactory;
		private readonly IContactCollectionConsultantProcessor _contactCollectionConsultantProcessor;
		private readonly IContactCollectionCityRealtyConsultantProcessor _contactCollectionCityRealtyConsultantProcessor;
		private readonly IContactCollectionParentContactProcessor _contactCollectionParentContactProcessor;
		private readonly IContactCollectionCompanyInfoProcessor _contactCollectionCompanyInfoProcessor;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly ICompanyLeadFlagProvider _companyLeadFlagProvider;

		public ContactSearcher(IContactsDAL contactsDAL, IContactsGetter contactsGetter, IContactsForClearingCenterManagerGetter contactsForClearingCenterManagerGetter, IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL,
			IAccountDAL accountDAL, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter, IMetadataMapperFactory metadataMapperFactory,
			IContactCollectionConsultantProcessor contactCollectionConsultantProcessor, IContactCollectionCityRealtyConsultantProcessor contactCollectionCityRealtyConsultantProcessor,
			IContactCollectionParentContactProcessor contactCollectionParentContactProcessor,
			IContactCollectionCompanyInfoProcessor contactCollectionCompanyInfoProcessor)
		{
			_contactsDAL = contactsDAL;
			_contactsGetter = contactsGetter;
			_contactsForClearingCenterManagerGetter = contactsForClearingCenterManagerGetter;
			_authorizationManager = authorizationManager;
			_applicationUserProvider = applicationUserProvider;
			_configurationBL = configurationBL;
			_accountDAL = accountDAL;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
			_metadataMapperFactory = metadataMapperFactory;
			_contactCollectionConsultantProcessor = contactCollectionConsultantProcessor;
			_contactCollectionCityRealtyConsultantProcessor = contactCollectionCityRealtyConsultantProcessor;
			_contactCollectionParentContactProcessor = contactCollectionParentContactProcessor;
			_contactCollectionCompanyInfoProcessor = contactCollectionCompanyInfoProcessor;
		}

		public ContactSearcher(IContactsDAL contactsDAL, IContactsGetter contactsGetter, IContactsForClearingCenterManagerGetter contactsForClearingCenterManagerGetter, IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL,
			IAccountDAL accountDAL, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter, IMetadataMapperFactory metadataMapperFactory,
			IContactCollectionConsultantProcessor contactCollectionConsultantProcessor, IContactCollectionCityRealtyConsultantProcessor contactCollectionCityRealtyConsultantProcessor,
			IContactCollectionParentContactProcessor contactCollectionParentContactProcessor,
			IContactCollectionCompanyInfoProcessor contactCollectionCompanyInfoProcessor, ITimeZoneBL timeZoneBL,
			ICompanyLeadFlagProvider companyLeadFlagProvider)
			: this(contactsDAL, contactsGetter, contactsForClearingCenterManagerGetter, authorizationManager, applicationUserProvider, configurationBL, accountDAL, contactInfoByContactESInfoGetter, metadataMapperFactory, 
			contactCollectionConsultantProcessor, 
			contactCollectionCityRealtyConsultantProcessor,
			contactCollectionParentContactProcessor,
			contactCollectionCompanyInfoProcessor)
		{
			_timeZoneBL = timeZoneBL;
			_companyLeadFlagProvider = companyLeadFlagProvider;
		}

		public async Task<IEnumerable<Contact>> SearchContactsAsync(
			string idAgent = null,
			string idContacts = null,
			string tag = null,
			int recordsFrom = 0,
			int? recordsTo = null,
			string searchTerm = null,
			string orderBy = "name",
			bool orderAscending = true,
			IEnumerable<ContactType> contactTypes = null,
			IEnumerable<ContactType> excludedContactTypes = null,
			IEnumerable<IntValue> contactStatuses = null,
			IEnumerable<IntValue> leadTypes = null,
			string leadFlag = null,
			int? idAppUserConsultant = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var agentInfos = _authorizationManager.UserHasConsultantBehaviour
				? await _accountDAL.GetTeamMembersByIdAppUserAsync(user.IdAppUser)
				: await _accountDAL.GetTeamMembersByTeamLeadIdAppUserAsync(user.IdAppUser);
			var teamMembers = agentInfos.ToList();

			//id agent can be sent for when filtering for agent team members
			if ((string.Equals(idAgent, "-1") || string.IsNullOrEmpty(idAgent)) && user.IsAgent)
			{
				idAgent = user.IdAgent;
			}
			else if (string.Equals(idAgent, "-1"))
			{
				idAgent = string.Empty;
			}

			var consultants = idAppUserConsultant != null ? new List<int> { idAppUserConsultant.Value } : null;
			if (_authorizationManager.UserHasConsultantBehaviour && user.IsAgent)
			{
				consultants = new List<int> {user.IdAppUser};
				if (string.Equals(idAgent, user.IdAgent))
				{
					idAgent = null;
				}

				if (idAppUserConsultant == null)
				{
					consultants.AddRange(teamMembers.Select(item => item.IdAppUser));
				}
			}
			else if (_authorizationManager.UserHasCityRealtyManagerBehaviour && idAppUserConsultant == null)
			{
				consultants = (await _accountDAL.GetDECityRealtyConsultantsAndManagers(user.CurrentContext.IdAppUserContext)).Select(item => item.IdAppUser).ToList();
			}

			var idContactsCollection = !string.IsNullOrEmpty(idContacts)
				? idContacts.Split(new[] {","}, StringSplitOptions.None).ToList().ConvertAll(int.Parse)
				: Enumerable.Empty<int>();

			var idTagCollection = !string.IsNullOrEmpty(tag)
				? tag.Split(new[] {","}, StringSplitOptions.None).ToList().ConvertAll(
					item => new IntValueInfo {Value = int.Parse(item)})
				: Enumerable.Empty<IntValueInfo>();

			var tags = !string.Equals(tag, "-1")
				? (IEnumerable<string>) (await _contactsDAL.GetTagsByIdsAsync(idTagCollection)).ToList().ConvertAll(
					item => item.Key)
				: new[] {tag};

			var contactTypeKeys = contactTypes != null
				? await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactTypes.ToList()
					.ConvertAll(item => item.IdContactType))
				: Enumerable.Empty<string>();

			var excludedContactTypeKeys = excludedContactTypes != null
				? await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(excludedContactTypes
					.ToList().ConvertAll(item => item.IdContactType))
				: Enumerable.Empty<string>();

			var contactStatusesKeys = contactStatuses != null
				? await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeysByIdsAsync(contactStatuses
					.ToList().ConvertAll(item => item.Value))
				: Enumerable.Empty<string>();

			var leadTypeKeys = leadTypes != null
				? await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeysByIdsAsync(leadTypes.ToList()
					.ConvertAll(item => item.Value))
				: Enumerable.Empty<string>();

			var secondaryOwnerAssignment = _configurationBL.IsConfigurationFeatureEnabled(
				ConfigurationFeature.EnableCityRealtyConsultantDisplayOnContactManager);

			var sharedTags = (await _contactsDAL.GetContactTagsAsync(user.IdAppUser)).Where(item => item.IsCompanySendOnly).Select(item => item.Key);

			var flag = _authorizationManager.UserHasClearingCenterManagerBehaviour ? _companyLeadFlagProvider.Value : leadFlag;

			Tuple<IEnumerable<ContactESInfo>, int> contacts = null;

			if (_authorizationManager.UserHasClearingCenterManagerBehaviour)
			{
				contacts = await _contactsForClearingCenterManagerGetter.GetAsync(user.AccountHierarchy,
					idAgent?.ToLower(), idContactsCollection, tags, sharedTags, recordsFrom, recordsTo - recordsFrom,
					searchTerm?.ToLower(), orderBy, orderAscending, contactTypeKeys, excludedContactTypeKeys,
					contactStatusesKeys, leadTypeKeys, new List<int> { user.IdAppUser }, consultants,
					_configurationBL.AllowBrokerAccessAgentContacts(), _configurationBL.AllowAgentAccessBrokerContacts());
			}
			else
			{
				contacts = await _contactsGetter.GetAsync(user.AccountHierarchy,
					idAgent?.ToLower(), idContactsCollection, tags, sharedTags, recordsFrom, recordsTo - recordsFrom,
					searchTerm?.ToLower(), orderBy, orderAscending, contactTypeKeys, excludedContactTypeKeys,
					contactStatusesKeys, leadTypeKeys, flag, consultants, secondaryOwnerAssignment,
					_configurationBL.AllowBrokerAccessAgentContacts(), _configurationBL.AllowAgentAccessBrokerContacts(),
					!_authorizationManager.UserHasConsultantBehaviour ? teamMembers.Select(item => item.IdAgent) : null);
			}

			var contactInfoCollection = await Task.WhenAll(contacts.Item1.ToList()
				.ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection).ToList();

			if (result.Any())
			{
				result.First().TotalResults = contacts.Item2;
				await _contactCollectionParentContactProcessor.ProcessAsync(result);
				if (_configurationBL.IsConfigurationFeatureEnabled(ConfigurationFeature
					.EnableCityRealtyConsultantDisplayOnContactManager))
				{
					await _contactCollectionCityRealtyConsultantProcessor.ProcessAsync(result);
				}
				else
				{
					await _contactCollectionConsultantProcessor.ProcessAsync(result);
				}

				await _contactCollectionCompanyInfoProcessor.ProcessAsync(result);
			}

			return result;
		}

		public async Task<Tuple<IEnumerable<ContactAssignment>, int>> SearchContactsByAgentAndDateAssignedAsync(
			string idAgent,
			DateTime startAssignedDate,
			DateTime endAssignedDate,
			int recordsFrom = 0,
			int? recordsTo = null,
			string orderBy = "dateassigned",
			bool orderAscending = false,
			string searchTerm = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var timeConvertedToServerTimeZone = _timeZoneBL.ConvertToServerTimeZone(startAssignedDate,
				user.UTCOffsetMinutes);
			var startAssignedServerDate = timeConvertedToServerTimeZone ?? new DateTime();

			timeConvertedToServerTimeZone = _timeZoneBL.ConvertToServerTimeZone(endAssignedDate, user.UTCOffsetMinutes);
			var endAssignedServerDate = timeConvertedToServerTimeZone ?? new DateTime();

			var contactESInfoTuple = await _contactsDAL.SearchContactsByAgentAndDateAssignedAsync(user.AccountHierarchy,
				idAgent?.ToLower(), startAssignedServerDate, endAssignedServerDate, recordsFrom,
				recordsTo - recordsFrom, orderBy, orderAscending, searchTerm?.ToLower());

			var contactAssignmentInfoCollection = Mapper.Map<IEnumerable<ContactAssignmentInfo>>(
				contactESInfoTuple.Item1).ToList();

			if (contactAssignmentInfoCollection.Any())
			{
				var inquiryData = (await _contactsDAL.GetInquiryDataByIdContactsAsync(
						contactAssignmentInfoCollection.Select(item => new IntValueInfo {Value = item.IdContact})))
					.ToDictionary(item => item.IdContact, item => item);

				if (inquiryData.Any())
				{
					foreach (var contact in contactAssignmentInfoCollection.Where(
						c => inquiryData.ContainsKey(c.IdContact)))
					{
						contact.InquiryInfo = inquiryData[contact.IdContact].InquiryInfo;
						var record = await _metadataMapperFactory.LeadTypeMetadataMapper.GetRecordByMetadataKeyAsync(
							contact.Source);
						if (record != null)
						{
							contact.Source = record.Name;
						}
					}
				}
			}

			var contacts = Mapper.Map<IEnumerable<ContactAssignment>>(contactAssignmentInfoCollection);
			return new Tuple<IEnumerable<ContactAssignment>, int>(contacts, contactESInfoTuple.Item2);
		}
	}
}
