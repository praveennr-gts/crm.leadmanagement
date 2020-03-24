using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public class ContactsByIdCampaignSearcher : BaseBL, IContactsByIdCampaignSearcher
	{
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ContactsByIdCampaignSearcher(IApplicationUserProvider applicationUserProvider, IContactsByContactIdsResultGetter contactsByContactIdsResultGetter, IContactsDAL contactsDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_contactsDAL = contactsDAL;
		}
		public async Task<IEnumerable<LeadSuggestResult>> GetAsync(int IdCampaign)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			// get ids from DB
			var idContact = await _contactsDAL.GetContactsByIdCampaign(IdCampaign, user.CurrentContext.IdAppUserContext);
			// get contacts from ES
			var contacts = await _contactsByContactIdsResultGetter.GetAsync(idContact, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.IdLead, contact => contact.IdAgent, contact => contact.AgentName, contact => contact.FirstName, contact => contact.LastName, contact => contact.Emails });
			var result = Mapper.Map<IEnumerable<LeadSuggestResult>>(contacts).ToList();

			return result;

		}
	}
}
