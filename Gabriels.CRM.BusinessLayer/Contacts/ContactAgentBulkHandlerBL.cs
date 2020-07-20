using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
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
			var user = _applicationUserProvider.GetApplicationUser();
			
			var appUserAgent = await _accountDAL.GetApplicationUsersByIdAgentsAsync(new List<string> { idAgent });
			
			if (!(appUserAgent.Any() && idContacts.Any()))
				return;

			ApplicationUserInfo appUserAgentInfo = appUserAgent.First();

			string agentName = $"{ appUserAgentInfo.FirstName ?? "" } { appUserAgentInfo.LastName ?? "" }";
			
			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idContacts);

			await _contactsDAL.BulkUpdateContactAgentAsync(idContactsInfo, user.IdAppUser, idAgent);

			await _contactsDAL.BulkUpdateContactESAgentAsync(idContacts.ToList().ConvertAll(p => p.Value), appUserAgentInfo.IdAccountGroup, appUserAgentInfo.IdAccount, appUserAgentInfo.AccountHierarchy, appUserAgentInfo.IdRecord, agentName.Trim());

		}
	}
}
