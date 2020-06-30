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
	[Authorize(new[] { PermissionKey.AddEditContact })]
	public class ContactSharedAgentBulkHandlerBL : BaseBL, IContactSharedAgentBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAccountDAL _accountDAL;

		public ContactSharedAgentBulkHandlerBL(IApplicationUserProvider applicationUserProvider,
			IContactsDAL contactsDAL, IAccountDAL accountDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_accountDAL = accountDAL;
		}

		public async Task BulkUpdateContactSharedAgentAsync(IEnumerable<IntValue> idContacts,
			IEnumerable<IntValue> idAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			if (!idContacts.Any() || !idAgents.Any())
			{
				return;
			}

			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idContacts);
			var idAgentsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idAgents);

			await _contactsDAL.BulkUpdateContactSharedAgentAsync(user.CurrentContext.IdAppUserContext, idContactsInfo, idAgentsInfo);

			//await _contactsDAL.BulkUpdateContactESAgentAsync(idContacts.ToList().ConvertAll(p => p.Value),
			//	appUserAgentInfo.IdAccountGroup, appUserAgentInfo.IdAccount, appUserAgentInfo.AccountHierarchy,
			//	appUserAgentInfo.IdRecord, agentName.Trim());
		}

		public async Task UpdateContactSharedAgent(int idAppUser, int idContact, IEnumerable<IntValueInfo> idAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			if (!idAgents.Any())
			{
				return;
			}

			var idAgentsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idAgents);

			await _contactsDAL.UpdateContactSharedAgent(user.IdAppUser, idContact, idAgentsInfo);

			//await _contactsDAL.UpdateContactESAgentAsync(idContacts.ToList().ConvertAll(p => p.Value),
			//	appUserAgentInfo.IdAccountGroup, appUserAgentInfo.IdAccount, appUserAgentInfo.AccountHierarchy,
			//	appUserAgentInfo.IdRecord, agentName.Trim());
		}
	}
}
