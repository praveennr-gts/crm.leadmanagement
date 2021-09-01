using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Common;

namespace Gabriels.CRM.BusinessLayer.Tags.Getters
{
	public class AppUserTagsSearcher : BaseBL, IAppUserTagsSearcher
	{
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITagsContactsCountGetter _tagsContactsCountGetter;
		private readonly ITagsContactsCountForClearingCenterManagerGetter _tagsContactsCountForClearingCenterManagerGetter;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsDAL _contactsDAL;
		private readonly IConfigurationBL _configurationBL;


		public AppUserTagsSearcher(IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider, ITagsContactsCountGetter tagsContactsCountGetter, ITagsContactsCountForClearingCenterManagerGetter tagsContactsCountForClearingCenterManagerGetter, IAccountDAL accountDAL, IContactsDAL contactsDAL, IConfigurationBL configurationBL)
		{
			_authorizationManager = authorizationManager;
			_applicationUserProvider = applicationUserProvider;
			_tagsContactsCountGetter = tagsContactsCountGetter;
			_tagsContactsCountForClearingCenterManagerGetter = tagsContactsCountForClearingCenterManagerGetter;
			_accountDAL = accountDAL;
			_contactsDAL = contactsDAL;
			_configurationBL = configurationBL;
		}

		private async Task<IDictionary<string, long?>> GetTagsWithCount()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idAgent = !_authorizationManager.UserHasConsultantBehaviour ? user.CurrentContext.IdAgent : null;

			var teamMembers = user.IsAgent && !_authorizationManager.UserHasConsultantBehaviour && _configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableTeamLeadToViewTeamContacts) ? await _accountDAL.GetTeamMembersThatAllowContactsByTeamLeadAsync(user.CurrentContext.IdAppUserContext) : Enumerable.Empty<AgentInfo>();

			var consultants = await GetConsultants();

			var agents = GetAgentsFromTeam(teamMembers);

			if (_authorizationManager.UserHasClearingCenterManagerBehaviour)
			{
				return await _tagsContactsCountForClearingCenterManagerGetter.GetAsync(user.CurrentContext.AccountHierarchy, new List<int> { user.IdAppUser });
			}
			return await _tagsContactsCountGetter.GetAsync(user.CurrentContext.AccountHierarchy, idAgent, consultants, agents);
		}

		public async Task<IEnumerable<ContactTag>> GetAsync(bool includePredefined = true, bool includeCompany = true, bool includeCompanySendOnly = false, bool includeCreatedByInfo = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			IDictionary<string, long?> tagsWithContactsCountDictionary = await GetTagsWithCount();

			var tags = await _contactsDAL.GetContactTagsAsync(user.CurrentContext.IdAppUserContext, includePredefined, includeCompany, includeCompanySendOnly, includeCreatedByInfo);

			Parallel.ForEach(tags, item =>
			{
				if (!string.IsNullOrEmpty(item.Key) && tagsWithContactsCountDictionary.ContainsKey(item.Key))
				{
					item.NumberOfContacts = tagsWithContactsCountDictionary[item.Key];
				}
			});

			return Mapper.Map<IEnumerable<ContactTag>>(tags);
		}

		public async Task<IEnumerable<ContactTag>> GetTagsWithCountForDripAsync(IEnumerable<StringValue> idAgents = null, bool onBehalfOfMultipleAgents = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			IDictionary<string, long?> tagsWithContactsCountDictionary = await GetTagsWithCount();

			var tags = await _contactsDAL.GetContactTagsForDripAsync(user.CurrentContext.IdAppUserContext, Mapper.Map<IEnumerable<StringValueInfo>>(idAgents), onBehalfOfMultipleAgents);

			Parallel.ForEach(tags, item =>
			{
				if (!string.IsNullOrEmpty(item.Key) && tagsWithContactsCountDictionary.ContainsKey(item.Key))
				{
					item.NumberOfContacts = tagsWithContactsCountDictionary[item.Key];
				}
			});

			return Mapper.Map<IEnumerable<ContactTag>>(tags);
		}

		private async Task<List<int>> GetConsultants()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			List<int> consultants = null;
			if (_authorizationManager.UserHasConsultantBehaviour && user.IsAgent)
			{
				consultants = new List<int> { user.IdAppUser };
			}
			else if (_authorizationManager.UserHasCityRealtyManagerBehaviour)
			{
				consultants = (await _accountDAL.GetDECityRealtyConsultantsAndManagers(user.CurrentContext.IdAppUserContext)).Select(item => item.IdAppUser).ToList();
			}

			return consultants;
		}

		private IEnumerable<string> GetAgentsFromTeam(IEnumerable<AgentInfo> teamMembers)
		{
			return !_authorizationManager.UserHasConsultantBehaviour ? teamMembers.Select(item => item.IdAgent) : null;
		}
	}
}