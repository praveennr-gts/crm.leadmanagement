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
	[Authorize(new[] { PermissionKey.AddEditContact })]
	public class ContactSharedAgentBulkHandlerBL : BaseBL, IContactSharedAgentBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDal;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAccountDAL _accountDal;

		public ContactSharedAgentBulkHandlerBL(IApplicationUserProvider applicationUserProvider,
			IContactsDAL contactsDal, IAccountDAL accountDal)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDal = contactsDal;
			_accountDal = accountDal;
		}

		/// <summary>
		/// Bulk update Contacts' Shared Agents
		/// </summary>
		/// <param name="idContacts"></param>
		/// <param name="idAgents"></param>
		/// <returns></returns>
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

			await _contactsDal.BulkUpdateContactSharedAgentAsync(user.CurrentContext.IdAppUserContext, idContactsInfo, idAgentsInfo);

			//await _contactsDAL.BulkUpdateContactESAgentAsync(idContacts.ToList().ConvertAll(p => p.Value),
			//	appUserAgentInfo.IdAccountGroup, appUserAgentInfo.IdAccount, appUserAgentInfo.AccountHierarchy,
			//	appUserAgentInfo.IdRecord, agentName.Trim());
		}
	}
}
