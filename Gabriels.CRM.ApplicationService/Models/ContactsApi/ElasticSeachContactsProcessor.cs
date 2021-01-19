using AutoMapper;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.ApplicationService.Models.ContactsApi
{
	public class ElasticSearchContactsProcessor : IElasticSearchContactsProcessor
	{
		private readonly IAccountBL _accountBL;
		private readonly IMapper _mapper;

		public ElasticSearchContactsProcessor(IAccountBL accountBL, IMapper mapper)
		{
			_accountBL = accountBL;
			_mapper = mapper;
		}

		/// <summary>
		/// Add agent info to the contacts from result.
		/// </summary>
		/// <param name="list"></param>
		/// <returns></returns>
		public async Task<IEnumerable<Contact>> ProcessContactsESInfo(IEnumerable<ContactESInfo> list)
		{
			if (list == null)
			{
				return null;
			}

			var contactESInfos = list.ToList();
			if (!contactESInfos.Any())
			{
				return new List<Contact>();
			}

			var idAgents = contactESInfos.Select(contact => contact.IdAgent);
			var appUserLookup = (await _accountBL.GetApplicationUsersByIdAgentsAsync(idAgents))?.ToList();

			if (appUserLookup == null || !appUserLookup.Any())
			{
				return _mapper.Map<List<Contact>>(contactESInfos);
			}

			var processedContacts = new List<Contact>();
			foreach (var contactESInfo in contactESInfos)
			{
				var contact = _mapper.Map<Contact>(contactESInfo);
				var item = appUserLookup.FirstOrDefault(rec => string.Equals(rec.IdAgent, contactESInfo.IdAgent,
					StringComparison.CurrentCultureIgnoreCase));
				if (item != null)
				{
					contact.AgentEmail = item.Email;
				}

				processedContacts.Add(contact);
			}

			return processedContacts;
		}
	}
}
