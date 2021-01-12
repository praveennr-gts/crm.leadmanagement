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
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public class ContactsSearcher : BaseBL, IContactsSearcher
	{
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsDAL _contactsDAL;
		private readonly IContactsForAgentGetter _contactsForAgentGetter;
		private readonly IContactsForAdminGetter _contactsForAdminGetter;
		private readonly IContactsForClearingCenterManagerGetter _contactsForClearingCenterManagerGetter;
		private readonly IContactsForClearingCenterAndCityRealtyGetter _contactsForClearingCenterAndCityRealtyGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;
		private readonly IMetadataMapperFactory _metadataMapperFactory;
		private readonly IContactCollectionConsultantProcessor _contactCollectionConsultantProcessor;
		private readonly IContactCollectionCityRealtyClearingCenterConsultantProcessor _contactCollectionCityRealtyClearingCenterConsultantProcessor;
		private readonly IContactCollectionParentContactProcessor _contactCollectionParentContactProcessor;
		private readonly IContactCollectionCompanyInfoProcessor _contactCollectionCompanyInfoProcessor;
		private readonly ITimeZoneBL _timeZoneBL;

		public ContactsSearcher(IContactsDAL contactsDAL, IContactsForAgentGetter contactsForAgentGetter,
			IContactsForClearingCenterManagerGetter contactsForClearingCenterManagerGetter,
			IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider,
			IConfigurationBL configurationBL, IAccountDAL accountDAL,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter,
			IMetadataMapperFactory metadataMapperFactory,
			IContactCollectionConsultantProcessor contactCollectionConsultantProcessor,
			IContactCollectionCityRealtyClearingCenterConsultantProcessor
				contactCollectionCityRealtyClearingCenterConsultantProcessor,
			IContactCollectionParentContactProcessor contactCollectionParentContactProcessor,
			IContactCollectionCompanyInfoProcessor contactCollectionCompanyInfoProcessor,
			IContactsForClearingCenterAndCityRealtyGetter contactsForClearingCenterAndCityRealtyGetter,
			IContactsForAdminGetter contactsForAdminGetter)
		{
			_contactsDAL = contactsDAL;
			_contactsForAgentGetter = contactsForAgentGetter;
			_contactsForClearingCenterManagerGetter = contactsForClearingCenterManagerGetter;
			_authorizationManager = authorizationManager;
			_applicationUserProvider = applicationUserProvider;
			_configurationBL = configurationBL;
			_accountDAL = accountDAL;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
			_metadataMapperFactory = metadataMapperFactory;
			_contactCollectionConsultantProcessor = contactCollectionConsultantProcessor;
			_contactCollectionCityRealtyClearingCenterConsultantProcessor =
				contactCollectionCityRealtyClearingCenterConsultantProcessor;
			_contactCollectionParentContactProcessor = contactCollectionParentContactProcessor;
			_contactCollectionCompanyInfoProcessor = contactCollectionCompanyInfoProcessor;
			_contactsForClearingCenterAndCityRealtyGetter = contactsForClearingCenterAndCityRealtyGetter;
			_contactsForAdminGetter = contactsForAdminGetter;
		}

		public ContactsSearcher(IContactsDAL contactsDAL, IContactsForAgentGetter contactsForAgentGetter,
			IContactsForClearingCenterManagerGetter contactsForClearingCenterManagerGetter,
			IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider,
			IConfigurationBL configurationBL,
			IAccountDAL accountDAL, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter,
			IMetadataMapperFactory metadataMapperFactory,
			IContactCollectionConsultantProcessor contactCollectionConsultantProcessor,
			IContactCollectionCityRealtyClearingCenterConsultantProcessor
				contactCollectionCityRealtyConsultantProcessor,
			IContactCollectionParentContactProcessor contactCollectionParentContactProcessor,
			IContactCollectionCompanyInfoProcessor contactCollectionCompanyInfoProcessor,
			IContactsForClearingCenterAndCityRealtyGetter contactsForClearingCenterAndCityRealtyGetter,
			IContactsForAdminGetter contactsForAdminGetter, ITimeZoneBL timeZoneBL)
			: this(contactsDAL, contactsForAgentGetter, contactsForClearingCenterManagerGetter, authorizationManager,
				applicationUserProvider, configurationBL, accountDAL, contactInfoByContactESInfoGetter,
				metadataMapperFactory, contactCollectionConsultantProcessor,
				contactCollectionCityRealtyConsultantProcessor, contactCollectionParentContactProcessor,
				contactCollectionCompanyInfoProcessor, contactsForClearingCenterAndCityRealtyGetter,
				contactsForAdminGetter)
		{
			_timeZoneBL = timeZoneBL;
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
			int? idAppUserConsultant = null,
			bool? syncWithResource = null,
			bool? excludeUnengagedContacts = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var consultants = idAppUserConsultant != null
				? new List<int> { idAppUserConsultant.Value }
				: null;
			if (_authorizationManager.UserHasConsultantBehaviour && user.IsAgent) // shouldn't we also check for idAppUserConsultant == null?
			{
				consultants = new List<int> { user.IdAppUser };
				if (string.Equals(idAgent, user.IdAgent))
				{
					idAgent = null;
				}
			}
			else if (_authorizationManager.UserHasCityRealtyManagerBehaviour && idAppUserConsultant == null)
			{
				consultants = (await _accountDAL.GetDECityRealtyConsultantsAndManagers(user.CurrentContext.IdAppUserContext))
					.Select(item => item.IdAppUser).ToList();
			}

			var idContactsCollection = !string.IsNullOrEmpty(idContacts)
				? idContacts.Split(new[] { "," }, StringSplitOptions.None).ToList().ConvertAll(int.Parse)
				: Enumerable.Empty<int>();

			var idTagCollection = !string.IsNullOrEmpty(tag)
				? tag.Split(new[] { "," }, StringSplitOptions.None).ToList().ConvertAll(
					item => new IntValueInfo { Value = int.Parse(item) })
				: Enumerable.Empty<IntValueInfo>();

			var tags = !string.Equals(tag, "-1")
				? (IEnumerable<string>)(await _contactsDAL.GetTagsByIdsAsync(idTagCollection)).ToList().ConvertAll(
					item => item.Key)
				: new[] { tag };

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

			var sharedTags = (await _contactsDAL.GetContactTagsAsync(user.CurrentContext.IdAppUserContext)).Where(item => item.IsCompanySendOnly).Select(item => item.Key);

			Tuple<IEnumerable<ContactESInfo>, int> contacts;

			if (_authorizationManager.UserHasClearingCenterManagerBehaviour)
			{
				//id agent can be sent for when filtering for agent team members
				if (!user.IsAgent && string.Equals(idAgent, "-1"))
				{
					idAgent = string.Empty;
				}
				contacts = await _contactsForClearingCenterManagerGetter.GetAsync(user.AccountHierarchy,
					idAgent?.ToLower(), idContactsCollection, tags, sharedTags, recordsFrom, recordsTo - recordsFrom,
					searchTerm?.ToLower(), orderBy, orderAscending, contactTypeKeys, excludedContactTypeKeys,
					contactStatusesKeys, leadTypeKeys, new List<int> { user.IdAppUser }, consultants,
					_configurationBL.AllowBrokerAccessAgentContacts(), syncWithResource, excludeUnengagedContacts);
			}
			else if (_authorizationManager.UserHasClearingCenterConsultantBehaviour ||
					 _authorizationManager.UserHasCityRealtyManagerBehaviour ||
					 _authorizationManager.UserHasCityRealtyConsultantBehaviour)
			{
				//id agent can be sent for when filtering for agent team members
				if (!user.IsAgent && string.Equals(idAgent, "-1"))
				{
					idAgent = string.Empty;
				}
				contacts = await _contactsForClearingCenterAndCityRealtyGetter.GetAsync(user.AccountHierarchy,
					idAgent?.ToLower(), idContactsCollection, tags, sharedTags, recordsFrom, recordsTo - recordsFrom,
					searchTerm?.ToLower(), orderBy, orderAscending, contactTypeKeys, excludedContactTypeKeys,
					contactStatusesKeys, leadTypeKeys, leadFlag, consultants, _configurationBL.AllowBrokerAccessAgentContacts(),
					syncWithResource, excludeUnengagedContacts);
			}
			else if (!user.IsAgent) /*check for admin*/
			{
				//id agent can be sent for when filtering for agent team members
				if (!user.IsAgent && string.Equals(idAgent, "-1"))
				{
					idAgent = string.Empty;
				}
				contacts = await _contactsForAdminGetter.GetAsync(user.AccountHierarchy,
					idAgent?.ToLower(), idContactsCollection, tags, sharedTags, recordsFrom, recordsTo - recordsFrom,
					searchTerm?.ToLower(), orderBy, orderAscending, contactTypeKeys, excludedContactTypeKeys,
					contactStatusesKeys, leadTypeKeys, leadFlag, consultants, _configurationBL.AllowBrokerAccessAgentContacts(),
					syncWithResource, excludeUnengagedContacts);
			}
			else
			{
				var teamMembers = user.IsAgent && !_authorizationManager.UserHasConsultantBehaviour &&
								  _configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableTeamLeadToViewTeamContacts)
					? await _accountDAL.GetTeamMembersThatAllowContactsByTeamLeadAsync(user.CurrentContext.IdAppUserContext)
					: Enumerable.Empty<AgentInfo>();

				var sharedIdAppUser = user.IsAgent && !_authorizationManager.UserHasConsultantBehaviour &&
									  !_authorizationManager.UserHasClearingCenterConsultantBehaviour &&
									  !_authorizationManager.UserHasCityRealtyManagerBehaviour &&
									  !_authorizationManager.UserHasCityRealtyConsultantBehaviour
					? user.IdAppUser
					: 0;

				var loggedInIdAgent = user.IsAgent && !_authorizationManager.UserHasConsultantBehaviour &&
									  !_authorizationManager.UserHasClearingCenterConsultantBehaviour &&
									  !_authorizationManager.UserHasCityRealtyManagerBehaviour &&
									  !_authorizationManager.UserHasCityRealtyConsultantBehaviour
					? user.IdAgent
					: null;

				if (string.Equals(loggedInIdAgent, idAgent, StringComparison.OrdinalIgnoreCase))
				{
					idAgent = null;
				}

				contacts = await _contactsForAgentGetter.GetAsync(sharedIdAppUser, loggedInIdAgent,
					idAgent?.ToLower(), idContactsCollection, tags, sharedTags, recordsFrom, recordsTo - recordsFrom,
					searchTerm?.ToLower(), orderBy, orderAscending, contactTypeKeys, excludedContactTypeKeys,
					contactStatusesKeys, leadTypeKeys, leadFlag, consultants, secondaryOwnerAssignment,
					_configurationBL.AllowBrokerAccessAgentContacts(), teamMembers.Select(item => item.IdAgent),
					syncWithResource, excludeUnengagedContacts);
			}

			var contactInfoCollection = contacts?.Item1?.ToList() != null
				? await Task.WhenAll(contacts?.Item1?.ToList().ConvertAll(async item =>
					await _contactInfoByContactESInfoGetter.GetRecordAsync(item)))
				: new ContactInfo[0];

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection).ToList();

			if (result.Any())
			{
				result.First().TotalResults = contacts.Item2;
				await _contactCollectionParentContactProcessor.ProcessAsync(result);
				if (_configurationBL.IsConfigurationFeatureEnabled(ConfigurationFeature
					.EnableCityRealtyConsultantDisplayOnContactManager))
				{
					await _contactCollectionCityRealtyClearingCenterConsultantProcessor.ProcessAsync(result);
				}
				else
				{
					await _contactCollectionConsultantProcessor.ProcessAsync(result);
				}

				await _contactCollectionCompanyInfoProcessor.ProcessAsync(result);
			}

			return result;
		}
	}
}
