using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Account;

namespace Gabriels.CRM.BusinessLayer.Contacts.Api
{
	public class ContactsApiBL : IContactsApiBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsApiGetter _contactsApiGetter;

		public ContactsApiBL(IContactsDAL contactsDAL, IAccountDAL accountDAL, IContactsApiGetter contactsApiGetter)
		{
			_contactsDAL = contactsDAL;
			_accountDAL = accountDAL;
			_contactsApiGetter = contactsApiGetter;
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, string, long>> GetContactsAsync(string accountHierarchy,
			string agentEmail, DateTime startDate, DateTime endDate, int from, int size)
		{
			var agentId = string.IsNullOrWhiteSpace(agentEmail)
				? null
				: await GetAgentIdByAgentEmailAsync(agentEmail);

			return await _contactsApiGetter.GetAsync(accountHierarchy, agentId,
				startDate, endDate, from: from, size: size);
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, string, long>> GetContactsWithScrollAsync(string scrollId,
			string scrollTimeout = "120s")
		{
			return await _contactsApiGetter.GetWithScrollAsync(scrollId, scrollTimeout);
		}

		public async Task<Tuple<IEnumerable<int>, long>> GetDeletedContactsAsync(int idAppUserContext,
			string agentEmail, DateTime startDate, DateTime endDate, int from, int size)
		{
			var agentId = string.IsNullOrWhiteSpace(agentEmail)
				? null
				: await GetAgentIdByAgentEmailAsync(agentEmail);

			var deletedContactsResult = (await _contactsDAL.GetDeletedContactsAsync(
				                            idAppUserContext, startDate, endDate, agentId))?.ToList() ??
			                            new List<ContactInfo>();
			var paginatedDeletedContactsResults = deletedContactsResult.Skip(from).Take(size).ToList();

			var paginatedDeletedContactsIdsResult = paginatedDeletedContactsResults.Any()
				? paginatedDeletedContactsResults.Select(contact => contact.IdContact).ToList()
				: new List<int>();

			return new Tuple<IEnumerable<int>, long>(paginatedDeletedContactsIdsResult, deletedContactsResult.Count);
		}

		private async Task<string> GetAgentIdByAgentEmailAsync(string email)
		{
			var agentInfo = await _accountDAL.GetAgentByAgentEmailAsync(email);
			return agentInfo?.IdAgent;
		}
	}
}
