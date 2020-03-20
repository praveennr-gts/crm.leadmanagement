using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;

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
		private readonly ICompanyLeadFlagProvider _companyLeadFlagProvider;
		
		public AppUserTagsSearcher(IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider, ITagsContactsCountGetter tagsContactsCountGetter, ITagsContactsCountForClearingCenterManagerGetter tagsContactsCountForClearingCenterManagerGetter, IAccountDAL accountDAL, IContactsDAL contactsDAL, ICompanyLeadFlagProvider companyLeadFlagProvider)
		{
			_authorizationManager = authorizationManager;
			_applicationUserProvider = applicationUserProvider;
			_tagsContactsCountGetter = tagsContactsCountGetter;
			_tagsContactsCountForClearingCenterManagerGetter = tagsContactsCountForClearingCenterManagerGetter;
			_accountDAL = accountDAL;
			_contactsDAL = contactsDAL;
			_companyLeadFlagProvider = companyLeadFlagProvider;
		}

		public async Task<IEnumerable<ContactTag>> GetAsync(bool includePredefined = true, bool includeCompany = true, bool includeCompanySendOnly = false, bool includeCreatedByInfo = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idAgent = !_authorizationManager.UserHasConsultantBehaviour ? user.IdAgent : null;

			var teamMembers = await GetTeamMembersAsync();

			var consultants = await GetConsultantsFromTeamAsync(teamMembers);

			var agents = GetAgentsFromTeam(teamMembers);

			IDictionary<string, long?> tagsWithContactsCountDictionary = null;

			if (_authorizationManager.UserHasClearingCenterManagerBehaviour)
			{
				tagsWithContactsCountDictionary = await _tagsContactsCountForClearingCenterManagerGetter.GetAsync(user.AccountHierarchy, new List<int> { user.IdAppUser });
			}
			else
			{
				tagsWithContactsCountDictionary = await _tagsContactsCountGetter.GetAsync(user.AccountHierarchy, idAgent, consultants, agents);
			}

			var tags = await _contactsDAL.GetContactTagsAsync(user.IdAppUser, includePredefined, includeCompany, includeCompanySendOnly, includeCreatedByInfo);

			Parallel.ForEach(tags, item =>
			{
				if (!string.IsNullOrEmpty(item.Key) && tagsWithContactsCountDictionary.ContainsKey(item.Key))
				{
					item.NumberOfContacts = tagsWithContactsCountDictionary[item.Key];
				}
			});

			return Mapper.Map<IEnumerable<ContactTag>>(tags);
		}

		private async Task<IEnumerable<AgentInfo>> GetTeamMembersAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var agentInfos = _authorizationManager.UserHasConsultantBehaviour
				? await _accountDAL.GetTeamMembersByIdAppUserAsync(user.IdAppUser)
				: await _accountDAL.GetTeamMembersByTeamLeadIdAppUserAsync(user.IdAppUser);
			
			return agentInfos.ToList();
		}

		private async Task<List<int>> GetConsultantsFromTeamAsync(IEnumerable<AgentInfo> teamMembers)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			List<int> consultants = null;
			if (_authorizationManager.UserHasConsultantBehaviour && user.IsAgent)
			{
				consultants = new List<int> { user.IdAppUser };

				consultants.AddRange(teamMembers.Select(item => item.IdAppUser));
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