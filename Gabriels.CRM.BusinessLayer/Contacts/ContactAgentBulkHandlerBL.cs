using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Authorize(new[] { PermissionKey.BulkReassignContactsAgents })]
	public class ContactAgentBulkHandlerBL : BaseBL, IContactAgentBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAccountDAL _accountDAL;

		public ContactAgentBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL, IAccountDAL accountDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_accountDAL = accountDAL;
		}

		public async Task BulkUpdateContactAgentAsync(IEnumerable<IntValue> idContacts, string idAgent)
		{
			var contacts = idContacts.ToList();
			var user = _applicationUserProvider.GetApplicationUser();
			
			var agent = (await _accountDAL.GetApplicationUsersByIdAgentsAsync(new List<string> {idAgent})).ToList();
			if (!(agent.Any() && contacts.Any()))
			{
				return;
			}
			var appUserAgentInfo = agent.First();
			
			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(contacts);

			await _contactsDAL.BulkUpdateContactAgentAsync(idContactsInfo, user.IdAppUser, idAgent);

			await _contactsDAL.BulkUpdateContactESAgentAsync(contacts.ConvertAll(p => p.Value),
				appUserAgentInfo.IdAccountGroup, appUserAgentInfo.IdAccount, appUserAgentInfo.AccountHierarchy,
				appUserAgentInfo.IdAgent, appUserAgentInfo.AgentName.Trim());
		}
	}
}
