using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.ApplicationService.Mappers;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.ApplicationService.Processors
{
	public class ElasticSearchContactsProcessor : IElasticSearchContactsProcessor
	{
		private readonly IExternalAuthorizationBL _externalAuthorizationBL;
		private readonly IMapper _mapper;

		public ElasticSearchContactsProcessor(IExternalAuthorizationBL externalAuthorizationBL)
		{
			_externalAuthorizationBL = externalAuthorizationBL;

			var contactProfile = new ContactsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(contactProfile);
				cfg.ValidateInlineMaps = false;
			});
			_mapper = mapperConfiguration.CreateMapper();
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
			var appUserLookup = (await _externalAuthorizationBL.GetApplicationUsersByIdAgentsAsync(idAgents))?.ToList();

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
					contact.AgentEmail = item.AgentEmail;
				}

				processedContacts.Add(contact);
			}

			return processedContacts;
		}
	}
}
