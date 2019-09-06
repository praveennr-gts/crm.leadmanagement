using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public partial class ContactSearcher : BaseBL, IContactSearcher
	{
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsDAL _contactsDAL;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;
		private readonly IMetadataMapperFactory _metadataMapperFactory;
		private readonly IContactCollectionConsultantProcessor _contactCollectionConsultantProcessor;
		private readonly IContactCollectionCityRealtyConsultantProcessor _contactCollectionCityRealtyConsultantProcessor;
		private readonly IContactCollectionParentContactProcessor _contactCollectionParentContactProcessor;
		private readonly IContactCollectionCompanyInfoProcessor _contactCollectionCompanyInfoProcessor;

		public ContactSearcher(IContactsDAL contactsDAL, IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL,
			IAccountDAL accountDAL, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter, IMetadataMapperFactory metadataMapperFactory,
			IContactCollectionConsultantProcessor contactCollectionConsultantProcessor, IContactCollectionCityRealtyConsultantProcessor contactCollectionCityRealtyConsultantProcessor,
			IContactCollectionParentContactProcessor contactCollectionParentContactProcessor,
			IContactCollectionCompanyInfoProcessor contactCollectionCompanyInfoProcessor)
		{
			_contactsDAL = contactsDAL;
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

			var enableAgentContactGroup = _configurationBL.IsConfigurationFeatureEnabled(ConfigurationFeature.EnableAgentContactGroup);

			var teamMembersIdAgents = (await _accountDAL.GetTeamMembersByTeamLeadIdAppUserAsync(user.IdAppUser)).Select(item => item.IdAgent);

			//if id agent is among team members then we dont filter by other team members
			if (teamMembersIdAgents.Contains(idAgent)) teamMembersIdAgents = null;

			//id agent can be sent for when filtering for agent team members
			if ((string.Equals(idAgent, "-1") || string.IsNullOrEmpty(idAgent)) && user.IsAgent)
			{
				idAgent = user.IdAgent;
			}
			else if (string.Equals(idAgent, "-1"))
			{
				idAgent = string.Empty;
			}

			if(_authorizationManager.UserHasConsultantBehaviour && user.IsAgent)
			{
				idAppUserConsultant = user.IdAppUser;

				if (string.Equals(idAgent, user.IdAgent))
				{
					idAgent = null;
				}
			}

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

			var contactStatusesKeys = contactStatuses != null
				? await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeysByIdsAsync(contactStatuses.ToList().ConvertAll(item => item.Value))
				: Enumerable.Empty<string>();

			var leadTypeKeys = leadTypes != null
				? await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeysByIdsAsync(leadTypes.ToList().ConvertAll(item => item.Value))
				: Enumerable.Empty<string>();

			var secondaryOwnerAssignmentType = _configurationBL.IsConfigurationFeatureEnabled(ConfigurationFeature.EnableCityRealtyConsultantDisplayOnContactManager)
						? SecondaryOwnerAssignmentType.CityRealty
						: null;

			var contacts = await _contactsDAL.SearchContactsAsync(enableAgentContactGroup, user.IdAppUser, user.IdAccountGroup, user.IdAccount, idAgent?.ToLower(),
				idContactsCollection, tags, recordsFrom,
				recordsTo - recordsFrom, searchTerm?.ToLower(), orderBy, orderAscending,
				contactTypeKeys, excludedContactTypeKeys, contactStatusesKeys, leadTypeKeys, leadFlag,
				idAppUserConsultant, secondaryOwnerAssignmentType,
				_configurationBL.AllowBrokerAccessAgentContacts(), _configurationBL.AllowAgentAccessBrokerContacts(),
				teamMembersIdAgents);

			var contactInfoCollection = await Task.WhenAll(contacts.Item1.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection);

			if (result.Any())
			{
				result.First().TotalResults = contacts.Item2;

				await _contactCollectionParentContactProcessor.ProcessAsync(result);

				if (!string.IsNullOrEmpty(secondaryOwnerAssignmentType))
					await _contactCollectionCityRealtyConsultantProcessor.ProcessAsync(result);
				else
					await _contactCollectionConsultantProcessor.ProcessAsync(result);

				await _contactCollectionCompanyInfoProcessor.ProcessAsync(result);
			}

			return result;
		}
	}
}