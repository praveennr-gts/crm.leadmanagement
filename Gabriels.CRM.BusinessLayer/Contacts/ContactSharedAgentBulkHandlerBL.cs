using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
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
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;

		public ContactSharedAgentBulkHandlerBL(IApplicationUserProvider applicationUserProvider,
			IContactsDAL contactsDal, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDal;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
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

			var contacts = idContacts?.ToList();
			if (contacts == null || idAgents == null || !contacts.Any() || !idAgents.Any())
			{
				return;
			}

			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idContacts);
			var sharedIdAppUsers = Mapper.Map<IEnumerable<IntValueInfo>>(idAgents);

			var sharedIdAppUsersList = sharedIdAppUsers.ToList();
			await _contactsDAL.BulkUpdateContactSharedAgentAsync(user.CurrentContext.IdAppUserContext, idContactsInfo,
				sharedIdAppUsersList);

			//update bulk es
			if (!_elasticSearchConfigurationProvider.Enabled)
			{
				return;
			}

			var sharedIdAppUsersESList = sharedIdAppUsersList.Select(i => i.Value).ToList();
			try
			{
				foreach (var idContact in contacts.Where(idContact => idContact.Value > 0)
					.Select(idContact => idContact))
				{
					var contactESInfo = new ContactESInfo
					{
						Id = idContact.Value,
						SharedIdAppUsers = sharedIdAppUsersESList
					};
					await _contactsDAL.UpdatePartialAsync(contactESInfo.Id, contactESInfo);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Bulk update SharedIdAppUsers", ex));
				throw;
			}
		}
	}
}
